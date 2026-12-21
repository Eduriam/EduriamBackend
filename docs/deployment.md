# Raspberry Pi deployment

The Windows development PC builds and tests Eduriam using Docker Desktop and a
repository-specific GitHub Actions runner. The Pi runs two Docker Compose projects,
each with an API, background jobs, scheduler and PostgreSQL 16 database.

| Environment | Directory on Pi | API origin | Public hostname |
|---|---|---|---|
| Stage | `~/eduriam/stage` | `http://127.0.0.1:8081` | `api-stage.eduriam.com` |
| Production | `~/eduriam/prod` | `http://127.0.0.1:8082` | `api.eduriam.com` |

The environments use independent Docker networks, database volumes and secrets.
They share immutable ARM64 application images identified by commit SHA.

## PC setup

Install .NET 10, Node.js, Docker Desktop (Linux containers), OpenSSH, GitHub CLI
and Task (`winget install Task.Task`). Authenticate the GitHub CLI with `gh auth login`.

The default SSH destination is `morcinus@192.168.14.104` and the existing
`~/.ssh/id_rsa_personal` key is used when available. Change these with
`EDURIAM_DEPLOY_HOST` and `EDURIAM_DEPLOY_IDENTITY` environment variables.
Verify the Pi host key from a trusted source and add it to known_hosts before
running automated deployments.

```powershell
task deploy:check
task deploy:prepare
```

In the repository's Settings → Actions → Runners, add a Windows x64 self-hosted
runner and give it the custom label `eduriam`. Install it outside the development
checkout, configure it under your normal Windows user, and start `run.cmd` at
sign-in after Docker Desktop is available. The runner must have access to the SSH
key, Docker Desktop, Node and Task. Workflows run only for trusted pushes and
releases. Use a private repository for the self-hosted runner.

## Pi configuration

`task deploy:prepare` generates independent database passwords, API signing keys
and CMS/internal client credentials in the Pi's `stage/secrets` and
`prod/secrets` directories. It preserves any existing files.

Complete each environment's `api.env` and `jobs.env` directly on the Pi using
the corresponding existing Google OAuth, Firebase, Stripe and email credentials.
Alternatively, authenticate Google Cloud CLI with an account that can read the
existing services and their Secret Manager references, then run
`task deploy:import-secrets ENV=stage` and `task deploy:import-secrets ENV=prod`.
The import preserves the generated Pi database, JWT and client credentials and
transfers integration values directly over SSH.
The files use Compose's raw env-file format, one variable per line. The
`AppSecretsJson` value must be valid single-line JSON, with
`FirebaseServiceAccountJson` containing the escaped JSON string for the service
account. Keep database passwords and the internal client ID/secret consistent
between the three files in each environment. Use the generated CMS client
credentials when configuring the corresponding CMS frontend.

See the example files in `deploy/`. The API initializes a fresh database through
EF Core migrations and provisions configured CMS and internal API clients on
startup. The background jobs container uses the corresponding API on its private
Docker network.

The API and jobs containers expose minimal health endpoints; the job invocation
endpoints stay on the private network. The scheduler calls streaks every minute,
reminders and tournaments every 15 minutes, with independent sequential loops for
each job.

## Releases

Push to `main` to run tests, build images and automatically deploy staging.

```powershell
task deploy                     # Request a staging deployment without a new push
task release VERSION=v1.0.0      # Publish a GitHub Release and deploy production
task status ENV=prod
task logs ENV=prod
task rollback VERSION=v1.0.0     # Redeploy an already deployed production version
```

The release command requires a clean synchronized `main` checkout and a healthy
staging deployment of the same commit. Production uses the existing ARM64 images
on the Pi and the Compose definition from the release tag. Keep the images for
deployments you may roll back to. A rollback does not revert database migrations;
check compatibility and back up the database before rolling back a schema change.

If a deployment fails after updating containers, its scheduler is stopped and
the attempted version is recorded. Inspect `task logs ENV=stage` or
`task logs ENV=prod` and rerun the workflow after resolving the error.

## Cloudflare

Add the domain to Cloudflare and import/verify all existing DNS records before
changing Websupport nameservers. Create a remotely managed Cloudflare Tunnel
and add the two public routes to the loopback origins above. On the Pi, store
its token as `TUNNEL_TOKEN=<token>` in
`~/eduriam/tunnel/tunnel.env` with file permissions `600`. Run
`task tunnel:up` from the PC to start the tunnel container with host networking
and automatic restart.

The staging API uses `api-stage.eduriam.com` for standard Cloudflare TLS coverage.
Update the staging frontend API URL and register the new Google OAuth callback
`https://api-stage.eduriam.com/api/auth/external/google/callback` before switching traffic.
Preserve the existing frontend DNS records and their DNS-only status where needed.
Keep Cloudflare cache bypassed for the API, and preserve the original host and
HTTPS scheme. Test the public health endpoint, authentication, CORS and webhooks
before disabling the former GCP services and schedulers.

The tunnel is independent of Nexus's existing LAN/Tailscale service.

## Backups

```powershell
task backup ENV=stage
task backup ENV=prod
```

These commands save timestamped PostgreSQL custom-format dumps in
`~/eduriam/{stage,prod}/backups`. Run `task backup:enable` to append daily
backups at 02:15 and 02:30 to the Pi user's existing crontab. The schedule skips
environments until their first successful deployment.

Copy backups to separate storage and periodically verify a test restore. Monitor
available disk space, especially after Docker builds and repeated deployments.
