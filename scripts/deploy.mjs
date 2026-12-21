import { spawn, spawnSync } from "node:child_process";
import { existsSync, readFileSync } from "node:fs";
import { homedir } from "node:os";
import { join } from "node:path";
import { pipeline } from "node:stream/promises";
import { fileURLToPath } from "node:url";
import { createGzip } from "node:zlib";
import { randomBytes } from "node:crypto";

const root = fileURLToPath(new URL("../", import.meta.url));
const target = process.env.EDURIAM_DEPLOY_HOST ?? "morcinus@192.168.14.104";
const defaultKey = join(homedir(), ".ssh", "id_rsa_personal");
const identity = process.env.EDURIAM_DEPLOY_IDENTITY ?? (existsSync(defaultKey) ? defaultKey : undefined);
const sshOptions = ["-o", "BatchMode=yes", "-o", "StrictHostKeyChecking=yes", "-o", "ConnectTimeout=10"];
if (identity) sshOptions.push("-i", identity, "-o", "IdentitiesOnly=yes");
const images = ["eduriam-api", "eduriam-jobs"];
const shaPattern = /^[a-f0-9]{40}$/;
const versionPattern = /^v(?:0|[1-9]\d*)\.(?:0|[1-9]\d*)\.(?:0|[1-9]\d*)$/;

if (!/^[\w.-]+@[\w.-]+$/.test(target)) throw new Error("Invalid EDURIAM_DEPLOY_HOST");

function command(program, args, { input, capture = false, allowFailure = false } = {}) {
    const result = spawnSync(program, args, {
        cwd: root,
        encoding: "utf8",
        input,
        stdio: [input === undefined ? "ignore" : "pipe", capture ? "pipe" : "inherit", "inherit"],
    });
    if (result.error) throw result.error;
    if (result.status !== 0) {
        if (allowFailure) return null;
        throw new Error(`${program} failed (exit ${result.status ?? result.signal}).`);
    }
    return capture ? result.stdout.trim() : undefined;
}

function remote(shell, options) {
    return command("ssh", [...sshOptions, "-T", target, shell], options);
}

function readDeploymentFile(file) {
    return readFileSync(join(root, "deploy", file), "utf8").replace(/\r\n/g, "\n");
}

function remoteAction(action, environment, args = [], options = {}) {
    return remote(`sh -s -- ${[action, environment, ...args].join(" ")}`, {
        input: readDeploymentFile("remote.sh"), ...options,
    });
}

function git(args, capture = false) {
    return command("git", args, { capture });
}

function gh(args, capture = false) {
    return command("gh", args, { capture });
}

function requireSha(sha) {
    if (!shaPattern.test(sha ?? "")) throw new Error("Expected a full commit SHA.");
    return sha;
}

function requireVersion(version) {
    if (!versionPattern.test(version ?? "")) throw new Error("Expected a version like v1.2.3.");
    return version;
}

function requireEnvironment(environment) {
    if (!["stage", "prod"].includes(environment)) throw new Error("Expected stage or prod.");
    return environment;
}

function committedMain() {
    if (git(["branch", "--show-current"], true) !== "main" || git(["status", "--porcelain"], true))
        throw new Error("Use a clean main checkout.");
    git(["fetch", "origin", "main", "--tags"]);
    const sha = requireSha(git(["rev-parse", "HEAD"], true));
    if (sha !== git(["rev-parse", "origin/main"], true))
        throw new Error("Push or synchronize main first.");
    return sha;
}

function assertDocker() {
    if (command("docker", ["info", "--format", "{{.OSType}}"], { capture: true }) !== "linux")
        throw new Error("Docker Desktop must be running with Linux containers.");
}

function prepare() {
    for (const environment of ["stage", "prod"]) {
        const directory = `~/eduriam/${environment}/secrets`;
        remote(`umask 077; mkdir -p ${directory}; chmod 700 ${directory}`);
        const databasePassword = randomBytes(32).toString("hex");
        const internalSecret = randomBytes(32).toString("hex");
        const cmsSecret = randomBytes(32).toString("hex");
        const replacements = {
            REPLACE_DATABASE_PASSWORD: databasePassword,
            REPLACE_INTERNAL_SECRET: internalSecret,
            REPLACE_CMS_SECRET: cmsSecret,
            REPLACE_API_JWT_KEY: randomBytes(48).toString("hex"),
            REPLACE_CMS_JWT_KEY: randomBytes(48).toString("hex"),
            REPLACE_INTERNAL_JWT_KEY: randomBytes(48).toString("hex"),
        };
        const existing = remote(`for file in database api jobs; do test ! -f ${directory}/$file.env || echo "$file"; done`, { capture: true });
        if (existing && existing.split(/\r?\n/).length !== 3)
            throw new Error(`Incomplete existing secrets in ${directory}; finish the files manually to keep credentials consistent.`);
        if (existing) continue;
        const contents = ["database", "api", "jobs"].map(file => {
            let value = readDeploymentFile(`${file}.env.example`);
            for (const [placeholder, replacement] of Object.entries(replacements))
                value = value.replaceAll(placeholder, replacement);
            if (environment === "prod") value = value.replaceAll("api-stage.eduriam.com", "api.eduriam.com");
            return [file, value];
        });
        for (const [file, value] of contents)
            remote(`umask 077; set -C; cat > ${directory}/${file}.env`, { input: value });
        console.log(`Generated ${environment} database, signing and client credentials. Complete integration settings on the Pi.`);
    }
    remote("umask 077; mkdir -p ~/eduriam; cat > ~/eduriam/remote.sh.new && mv ~/eduriam/remote.sh.new ~/eduriam/remote.sh", {
        input: readDeploymentFile("remote.sh"),
    });
    remote("umask 077; mkdir -p ~/eduriam/tunnel; cat > ~/eduriam/tunnel/compose.yaml.new && mv ~/eduriam/tunnel/compose.yaml.new ~/eduriam/tunnel/compose.yaml", {
        input: readDeploymentFile("tunnel.yaml"),
    });
    console.log("Deployment configuration created. Existing secret files were preserved.");
}

function enableBackups() {
    const shell = [
        "set -eu",
        "existing=$(crontab -l 2>/dev/null || true)",
        "if printf '%s\\n' \"$existing\" | grep -q '# eduriam-backup-stage$'; then",
        "  echo 'Eduriam backup schedule already installed.'; exit 0",
        "fi",
        "{ printf '%s\\n' \"$existing\";",
        "  printf '%s\\n' '15 2 * * * test -f \"$HOME/eduriam/stage/current\" && sh \"$HOME/eduriam/remote.sh\" backup stage # eduriam-backup-stage';",
        "  printf '%s\\n' '30 2 * * * test -f \"$HOME/eduriam/prod/current\" && sh \"$HOME/eduriam/remote.sh\" backup prod # eduriam-backup-prod';",
        "} | crontab -",
    ].join("\n");
    remote("sh -s", { input: shell });
}

function build(sha) {
    requireSha(sha);
    if (git(["rev-parse", "HEAD"], true) !== sha || git(["status", "--porcelain"], true))
        throw new Error("Docker builds must use the clean checkout of the selected commit.");
    assertDocker();
    for (const [image, dockerfile] of [
        [images[0], "src/Eduriam.Api/Dockerfile"],
        [images[1], "src/Eduriam.BackgroundJobs/Dockerfile"],
    ]) {
        command("docker", ["buildx", "build", "--platform", "linux/arm64", "--load",
            "--label", `org.opencontainers.image.revision=${sha}`,
            "-f", dockerfile, "-t", `${image}:${sha}`, "."]);
    }
}

function exitStatus(child) {
    return new Promise((resolve, reject) => {
        child.once("error", reject);
        child.once("close", (code, signal) =>
            code === 0 ? resolve() : reject(new Error(`${child.spawnfile} failed (${code ?? signal})`)));
    });
}

async function uploadImage(image, sha) {
    const tag = `${image}:${sha}`;
    const format = "{{.Os}}/{{.Architecture}} {{index .Config.Labels \"org.opencontainers.image.revision\"}}";
    const expected = `linux/arm64 ${sha}`;
    const remoteInspect = () => remote(`docker image inspect --format '${format}' '${tag}' 2>/dev/null || true`, { capture: true });
    const existing = remoteInspect();
    if (existing === expected) return;
    if (existing) throw new Error(`Unexpected existing image on Pi: ${tag}`);
    if (command("docker", ["image", "inspect", "--format", format, tag], { capture: true }) !== expected)
        throw new Error(`Invalid local image: ${tag}`);
    const save = spawn("docker", ["image", "save", tag], { cwd: root, stdio: ["ignore", "pipe", "inherit"] });
    const load = spawn("ssh", [...sshOptions, "-T", target, "docker image load"], { stdio: ["pipe", "inherit", "inherit"] });
    const results = await Promise.allSettled([exitStatus(save), exitStatus(load), pipeline(save.stdout, createGzip({ level: 1 }), load.stdin)]);
    const failure = results.find(result => result.status === "rejected");
    if (failure) throw failure.reason;
    if (remoteInspect() !== expected) throw new Error(`Image transfer failed for ${tag}`);
}

async function deploy(environment, sha, version, operation = "release") {
    requireEnvironment(environment);
    requireSha(sha);
    if (environment === "prod") requireVersion(version);
    else version = sha;
    remoteAction("validate", environment);
    const directory = `~/eduriam/${environment}/versions/${sha}`;
    remote(`umask 077; mkdir -p ${directory}`);
    if (environment === "stage") {
        for (const image of images) await uploadImage(image, sha);
    } else {
        for (const image of images) {
            const label = remote(`docker image inspect --format '{{index .Config.Labels "org.opencontainers.image.revision"}}' ${image}:${sha}`, { capture: true });
            if (label !== sha) throw new Error(`Stage image missing or invalid: ${image}:${sha}`);
        }
    }
    for (const file of ["compose.yaml", "scheduler.sh"]) {
        remote(`umask 077; cat > ${directory}/${file}.new && mv ${directory}/${file}.new ${directory}/${file}`, { input: readDeploymentFile(file) });
    }
    if (!["release", "rollback"].includes(operation)) throw new Error("Invalid deployment operation.");
    remoteAction("deploy", environment, [sha, version, operation]);
}

async function release(version) {
    requireVersion(version);
    const sha = committedMain();
    gh(["auth", "status"]);
    remoteAction("validate", "prod");
    if (remoteAction("current", "stage", [], { capture: true }) !== sha)
        throw new Error("The current main commit has not been successfully deployed to staging.");
    const existing = command("git", ["rev-parse", "--verify", `refs/tags/${version}^{commit}`], { capture: true, allowFailure: true });
    if (existing && existing !== sha) throw new Error("That release tag refers to another commit.");
    if (!existing) git(["tag", "-a", version, "-m", `Eduriam ${version}`, sha]);
    git(["push", "origin", `refs/tags/${version}`]);
    const published = command("gh", ["release", "view", version, "--json", "isDraft", "--jq", ".isDraft"], { capture: true, allowFailure: true });
    if (published === null) gh(["release", "create", version, "--verify-tag", "--title", version, "--generate-notes"]);
    else if (published === "true") gh(["release", "edit", version, "--draft=false"]);
    else console.log("Release already published. Check or rerun its production workflow in GitHub Actions.");
    for (let attempt = 0; attempt < 12; attempt++) {
        const runs = JSON.parse(gh(["run", "list", "--workflow", "production.yml", "--event", "release",
            "--commit", sha, "--limit", "20", "--json", "databaseId,headBranch"], true));
        const run = runs.find(entry => entry.headBranch === version);
        if (run) {
            gh(["run", "watch", String(run.databaseId), "--exit-status"]);
            return;
        }
        await new Promise(resolve => setTimeout(resolve, 5000));
    }
    console.log("Release published. Check GitHub Actions for the production deployment result.");
}

const [action, ...args] = process.argv.slice(2);
try {
    switch (action) {
        case "check":
            assertDocker();
            remoteAction("check", "stage");
            break;
        case "prepare":
            prepare();
            break;
        case "validate":
            remoteAction("validate", requireEnvironment(args[0] ?? "stage"));
            break;
        case "tunnel":
            remote("cd ~/eduriam/tunnel && test -s tunnel.env && docker compose -p eduriam-tunnel up -d --wait");
            break;
        case "enable-backups":
            enableBackups();
            break;
        case "build":
            build(args[0] ?? git(["rev-parse", "HEAD"], true));
            break;
        case "deploy":
            await deploy(args[0], args[1], args[2], args[3]);
            break;
        case "request-stage":
            committedMain();
            gh(["workflow", "run", "stage.yml", "--ref", "main"]);
            break;
        case "release":
            await release(args[0]);
            break;
        case "rollback":
            gh(["workflow", "run", "production.yml", "--ref", "main", "-f", `version=${requireVersion(args[0])}`]);
            break;
        case "status":
        case "logs":
        case "backup":
            remoteAction(action, requireEnvironment(args[0] ?? "stage"));
            break;
        default:
            throw new Error("Unknown deployment action.");
    }
} catch (error) {
    console.error(error.message);
    process.exitCode = 1;
}
