# EduriamBackend

.NET backend for Eduriam, consisting of:

- **User API** under `api/*`
- **CMS API** under `cms-api/*`
- **Internal API** under `api/internal/*` (JWT `InternalBearer`, clients in table `ExternalApiClient` with `Type = Internal`)

The code is split into `src/Eduriam.Api` (HTTP layer), `src/Eduriam.Application` (business logic), and `src/Eduriam.Data` (EF Core + Identity + migrations).

## Requirements

- .NET SDK compatible with the repo’s target framework (**net10.0**)
- Local development is designed around **.NET Aspire AppHost** + **PostgreSQL**

## Quickstart (recommended): Aspire AppHost

Run the distributed app from `src/Aspire.AppHost` (this provisions Postgres + pgAdmin and starts the API with the DB wired in):

```bash
dotnet run --project src/Aspire.AppHost
```

Then open Swagger UI (three docs are configured):

- `Eduriam API`: `v1`
- `Eduriam CMS API`: `cms`
- `Eduriam Internal API`: `internal`

The API registers these endpoints:

- `/swagger/v1/swagger.json`
- `/swagger/cms/swagger.json`
- `/swagger/internal/swagger.json`

## Run API only (without AppHost)

```bash
dotnet run --project src/Eduriam.Api
```

You must provide a reachable PostgreSQL connection string under:

- `ConnectionStrings:eduriamdb`

Note: the API runs EF migrations on startup (`MigrateAsync()`), so the DB must be reachable.

## Configuration

Configuration is primarily in `src/Eduriam.Api/appsettings.json` plus environment-specific overrides (e.g. `appsettings.Development.json`).

Secrets should be kept locally using **User Secrets** for the API project (`src/Eduriam.Api/Eduriam.Api.csproj` contains `UserSecretsId`).

### Required (core API)

- `ConnectionStrings:eduriamdb` — PostgreSQL connection string
- `Jwt:Key` — symmetric key for signing access/refresh tokens
- `CmsApiJwt:Key` — symmetric key for CMS bearer tokens
- `InternalApiJwt:Key` — symmetric key for Internal (`InternalBearer`) tokens  
  (`CmsApiJwt` and `InternalApiJwt` use the same option shape: `Key`, `Issuer`, `Audience`, `TokenExpirationMinutes`; see [`ClientJwtOptions`](src/Eduriam.Application/Options/ClientJwtOptions.cs).)

### Commonly configured

- `Jwt:Issuer`, `Jwt:Audience`, `Jwt:AccessTokenExpirationMinutes`, `Jwt:RefreshTokenExpirationMinutes`
- `CmsApiJwt:Issuer`, `CmsApiJwt:Audience`, `CmsApiJwt:TokenExpirationMinutes`
- `InternalApiJwt:Issuer`, `InternalApiJwt:Audience`, `InternalApiJwt:TokenExpirationMinutes`
- `Frontend:*` — used for building redirect URLs (registration, forgotten password, external login callback)
- `GoogleAuth:*` — external Google OAuth flow

### Secrets override via environment variable

The API supports loading Google OAuth + JWT/CMS/email secrets from one environment variable:

- `AppSecretsJson` — JSON with:
  - `GoogleAuth.ClientId` (maps to `GoogleAuth:ClientId`)
  - `GoogleAuth.ClientSecret` (maps to `GoogleAuth:ClientSecret`)
  - `GoogleAuth.RedirectUri` (maps to `GoogleAuth:RedirectUri`)
  - `Auth.CmsApiJwtKey` (maps to `CmsApiJwt:Key`)
  - `Auth.InternalApiJwtKey` (optional; maps to `InternalApiJwt:Key`)
  - `Auth.JwtKey` (maps to `Jwt:Key`)
  - `Auth.MailingApiKeys` (maps to `EmailSettings:ApiKey`)

`GoogleAuthJson` is still supported as a legacy fallback for Google-only overrides.

### Optional integrations

- `EmailSettings:*` — outgoing email (provider-specific API key/credentials)
- `Subscription:*` — subscription/trial settings
- Stripe (if used in your environment): API key + webhook secret
  - `Subscription:StripeApiKey`
  - `Subscription:WebhookSecret`
  - `Subscription:PriceId`

## Database & migrations

EF Core migrations live in `src/Eduriam.Data/Migrations/`. To add a migration:

```bash
dotnet ef migrations add <Name> --project src/Eduriam.Data --startup-project src/Eduriam.Api
```

To apply migrations (usually done automatically on API startup), you can also run:

```bash
dotnet ef database update --project src/Eduriam.Data --startup-project src/Eduriam.Api
```

## Background jobs (Cloud Function)

The `src/Eduriam.BackgroundJobs` project exposes `POST /api/jobs/{job}/run` (see `Function.cs`).

- **`tournaments`** — requires `ConnectionStrings__eduriamdb` and uses Dapper against Postgres. When a tournament closes with settlement data, the job calls `POST {BackgroundJobs:InternalApi:BaseUrl}/api/internal/auth/token` with `BackgroundJobs:InternalApi:ClientId` and `ClientSecret` (same shape as CMS client credentials), then calls `POST /api/internal/tournaments/settlement` with `Authorization: Bearer` using the returned access token. Clients are stored in the **`ExternalApiClient`** table; use **`Type = Internal`** (`ExternalClientType`) for background-job callers.
- **`streaks`** — requires **`ConnectionStrings__eduriamdb`** only. It runs [`StreaksJobHandler`](src/Eduriam.BackgroundJobs/Features/Streak/StreaksJobHandler.cs) in the Cloud Function using **Dapper + Postgres only** (no reference to `Eduriam.Application`, no HTTP to the user API).

In production, schedule **`POST …/api/jobs/streaks/run` every minute** (e.g. Google Cloud Scheduler) so streak freezes and streak loss are evaluated in each user’s configured time zone.

## Development notes (important conventions)

- Routes are derived from controller names, and the project applies **kebab-case** to controller routes
- Use `BaseApiController` for user API and `BaseCmsApiController` for CMS API
- Expected “user errors” should throw `HandledException` and are returned as `ProblemDetails` by the global exception handler

For Cursor-specific repo conventions that help with implementation speed, see `.cursor/rules/conventions.mdc`.

