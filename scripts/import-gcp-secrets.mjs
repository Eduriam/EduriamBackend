import { spawnSync } from "node:child_process";
import { existsSync } from "node:fs";
import { homedir } from "node:os";
import { join } from "node:path";

const target = process.env.EDURIAM_DEPLOY_HOST ?? "morcinus@192.168.14.104";
if (!/^[\w.-]+@[\w.-]+$/.test(target)) throw new Error("Invalid SSH target.");
const personalKey = join(homedir(), ".ssh", "id_rsa_personal");
const identity = process.env.EDURIAM_DEPLOY_IDENTITY ?? (existsSync(personalKey) ? personalKey : undefined);
const sshOptions = ["-o", "BatchMode=yes", "-o", "StrictHostKeyChecking=yes"];
if (identity) sshOptions.push("-i", identity, "-o", "IdentitiesOnly=yes");

function capture(program, args, input) {
    const result = spawnSync(program, args, {
        shell: program === "gcloud" && process.platform === "win32",
        encoding: "utf8",
        input,
        stdio: [input === undefined ? "ignore" : "pipe", "pipe", "inherit"],
        maxBuffer: 8 * 1024 * 1024,
    });
    if (result.error) throw result.error;
    if (result.status !== 0) throw new Error(`${program} failed. Check authentication and permissions.`);
    return result.stdout.trimEnd();
}

function gcloud(args) {
    return capture("gcloud", args);
}

function secretValue(project, reference, version) {
    const match = /^(?:projects\/([\w-]+)\/secrets\/)?([\w-]+)$/.exec(reference);
    if (!match || !/^[\w-]+$/.test(project) || !/^(?:latest|\d+)$/.test(version))
        throw new Error("Unsupported GCP Secret Manager reference.");
    return gcloud(["secrets", "versions", "access", version, "--secret", match[2], "--project", match[1] ?? project]);
}

function getApiSecrets(project, service) {
    const description = JSON.parse(gcloud([
        "run", "services", "describe", service, "--project", project,
        "--region", "europe-west1", "--format=json",
    ]));
    const env = description.spec.template.spec.containers.flatMap(container => container.env ?? []);
    const setting = env.find(entry => entry.name === "AppSecretsJson");
    if (!setting) throw new Error(`AppSecretsJson was not found on ${service}.`);
    const reference = setting.valueFrom?.secretKeyRef;
    return JSON.parse(reference ? secretValue(project, reference.name, reference.key) : setting.value);
}

function getJobsSecrets(project) {
    const description = JSON.parse(gcloud([
        "functions", "describe", "eduriam-background-jobs", "--gen2",
        "--project", project, "--region", "europe-west1", "--format=json",
    ]));
    const config = description.serviceConfig;
    const reference = (config.secretEnvironmentVariables ?? []).find(entry => entry.key === "AppSecretsJson");
    const value = reference
        ? secretValue(reference.projectId ?? project, reference.secret, reference.version)
        : config.environmentVariables?.AppSecretsJson;
    if (!value) throw new Error("AppSecretsJson was not found on the background jobs function.");
    return JSON.parse(value);
}

function readConfig(environment, file) {
    return capture("ssh", [...sshOptions, "-T", target, `cat ~/eduriam/${environment}/secrets/${file}.env`]);
}

function replaceAppSecrets(config, update) {
    const lines = config.split(/\r?\n/);
    const index = lines.findIndex(line => line.startsWith("AppSecretsJson="));
    if (index < 0) throw new Error("The generated deployment configuration is incomplete.");
    const existing = JSON.parse(lines[index].slice("AppSecretsJson=".length));
    lines[index] = `AppSecretsJson=${JSON.stringify(update(existing))}`;
    return lines.join("\n") + "\n";
}

function required(value, name) {
    if (typeof value !== "string" || !value || value.includes("REPLACE"))
        throw new Error(`Missing integration setting: ${name}`);
    return value;
}

function importEnvironment(environment, project, service) {
    const api = getApiSecrets(project, service);
    const jobs = getJobsSecrets(project);
    const firebaseApi = required(api.FirebaseServiceAccountJson ?? jobs.FirebaseServiceAccountJson, "API Firebase");
    const firebaseJobs = required(jobs.FirebaseServiceAccountJson, "jobs Firebase");
    JSON.parse(firebaseApi);
    JSON.parse(firebaseJobs);

    const apiConfig = replaceAppSecrets(readConfig(environment, "api"), existing => ({
        ...existing,
        GoogleAuth: {
            ...existing.GoogleAuth,
            ClientId: required(api.GoogleAuth?.ClientId, "Google OAuth client"),
            ClientSecret: required(api.GoogleAuth?.ClientSecret, "Google OAuth secret"),
        },
        Auth: { ...existing.Auth, MailingApiKeys: required(api.Auth?.MailingApiKeys, "email API key") },
        Subscription: {
            StripeApiKey: required(api.Subscription?.StripeApiKey, "Stripe API key"),
            WebhookSecret: required(api.Subscription?.WebhookSecret, "Stripe webhook secret"),
            PriceId: required(api.Subscription?.PriceId, "Stripe price ID"),
        },
        FirebaseServiceAccountJson: firebaseApi,
    }));
    const jobsConfig = replaceAppSecrets(readConfig(environment, "jobs"), existing => ({
        ...existing,
        FirebaseServiceAccountJson: firebaseJobs,
    }));

    for (const [file, contents] of [["api", apiConfig], ["jobs", jobsConfig]]) {
        const path = `~/eduriam/${environment}/secrets/${file}.env`;
        capture("ssh", [...sshOptions, "-T", target, `umask 077; cat > ${path}.new && mv ${path}.new ${path}`], contents);
    }
    console.log(`Imported ${environment} integration settings directly to the Pi.`);
}

try {
    const environment = process.argv[2] ?? "stage";
    if (environment === "stage") importEnvironment("stage", "eduriam-dev", "eduriam-backend-stage");
    else if (environment === "prod") importEnvironment("prod", "eduriam", "eduriam-backend");
    else throw new Error("Expected stage or prod.");
} catch (error) {
    // Do not display parsing errors that could include parts of a secret JSON value.
    console.error(error instanceof SyntaxError ? "Invalid JSON in integration configuration." : error.message);
    process.exitCode = 1;
}
