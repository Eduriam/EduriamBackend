# EduriamBackend

Backend services for Eduriam.

The solution exposes three HTTP surfaces:

- User API: `api/*`
- CMS API: `cms-api/*`
- Internal API: `internal-api/*`

Main projects:

- `src/Eduriam.Api` - HTTP host, auth schemes, middleware, controllers
- `src/Eduriam.Application` - business logic and models
- `src/Eduriam.Data` - EF Core entities, DbContext, migrations
- `src/Eduriam.BackgroundJobs` - Cloud Function jobs (`/api/jobs/{job}/run`)

## Prerequisites

- .NET SDK for the repo target framework (`net10.0`)
- PostgreSQL
- .NET Aspire (recommended local orchestration via `src/Aspire.AppHost`)

## Quickstart (recommended)

Run the local distributed app:

```bash
dotnet run --project src/Aspire.AppHost
```

This starts Postgres + pgAdmin + API with the database wired in.

With [Task](https://taskfile.dev/) installed, the same workflow is available through
`task run`, `task build` and `task test`.

Swagger docs:

- `/swagger/v1/swagger.json`
- `/swagger/cms/swagger.json`
- `/swagger/internal/swagger.json`

## Run API only

```bash
dotnet run --project src/Eduriam.Api
```

Required config:

- `ConnectionStrings:eduriamdb` must point to a reachable PostgreSQL instance.

The API runs migrations on startup (`MigrateAsync()`), so startup requires DB connectivity.

## Documentation

- [Configuration](docs/configuration.md)
- [Database and migrations](docs/database.md)
- [Background jobs](docs/background-jobs.md)
- [Study reminders](docs/study-reminders.md)
- [Development conventions](docs/development.md)
- [Raspberry Pi deployment and releases](docs/deployment.md)


## CMS course sync

Set `CourseSync__Destination=stage` on Stage App and `CourseSync__Destination=prod` on Production App. Set `CourseSync__MediaRoot=/app/course-sync-media` with the environment-specific Compose volume. The existing CMS client credentials authorize course revisions and asset uploads. Include this volume alongside the database in App backups.

A complete course revision is committed in one database transaction. Stable CMS course IDs select the App records managed by the integration. Course and lesson updates reuse App IDs, and retries of an applied or older revision return the current revision. Courses created through the sync are available through the normal product catalog once committed.
