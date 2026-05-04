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
  (`CmsApiJwt` and `InternalApiJwt` share the same property shape via [`ClientJwtOptionsBase`](src/Eduriam.Application/Options/ClientJwtOptionsBase.cs); bind as [`CmsJwtOptions`](src/Eduriam.Application/Options/CmsJwtOptions.cs) and [`InternalJwtOptions`](src/Eduriam.Application/Options/InternalJwtOptions.cs).)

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
  - `InternalApi` (optional nested object with `baseUrl`, `clientId`, `clientSecret` — not read by the API host; the **background jobs** Cloud Function merges it from the same `AppSecretsJson` variable when Google injects it there)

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

The `src/Eduriam.BackgroundJobs` project exposes `POST /api/jobs/{job}/run` (see `Function.cs`). Configure the function with environment variables (nested keys use `__`, e.g. `BackgroundJobs__TournamentSchedule__TimeZoneId`).

Required when running the **`tournaments`** job:

- `ConnectionStrings__eduriamdb` — PostgreSQL connection string
- `BackgroundJobs__TournamentSchedule__TimeZoneId` — IANA time zone id (e.g. `Europe/Prague`, `UTC`)
- `BackgroundJobs__TournamentSchedule__ActiveWeekDurationHours` — integer (default `164`)
- `BackgroundJobs__TournamentSlots__DefaultPromotionSlots` — integer
- `BackgroundJobs__TournamentSlots__DefaultDemotionSlots` — integer
- `BackgroundJobs__TournamentSlots__BottomLeaguePromotionSlots` — integer
- `BackgroundJobs__TournamentSlots__BottomLeagueDemotionSlots` — integer
- `BackgroundJobs__TournamentSlots__TopLeaguePromotionSlots` — integer
- `BackgroundJobs__TournamentSlots__TopLeagueDemotionSlots` — integer

Internal API (token + settlement) — set either discrete env vars and/or **`AppSecretsJson`**:

- `BackgroundJobs__InternalApi__BaseUrl`, `BackgroundJobs__InternalApi__ClientId`, `BackgroundJobs__InternalApi__ClientSecret`
- and/or **`AppSecretsJson`** with a nested **`InternalApi`** object (`baseUrl`, `clientId`, `clientSecret`); deserialized with case-insensitive property names. Each non-null JSON property overrides the corresponding configuration value (same merge idea as the API host).

When a tournament closes with settlement effects, the job obtains an internal JWT then calls `POST /api/internal/tournaments/settlement` with `Authorization: Bearer`. Callers must exist in **`ExternalApiClient`** with **`Type = Internal`**.

- **`streaks`** — requires **`ConnectionStrings__eduriamdb`** only. It runs [`StreaksJobHandler`](src/Eduriam.BackgroundJobs/Features/Streak/StreaksJobHandler.cs) in the Cloud Function using **Dapper + Postgres only** (no reference to `Eduriam.Application`, no HTTP to the user API).
- **`study-reminders`** — requires:
  - `ConnectionStrings__eduriamdb`
  - `BackgroundJobs__StudyReminders__FirebaseServiceAccountJson` (Firebase service-account JSON string)
  - optional tuning:
    - `BackgroundJobs__StudyReminders__RecentSessionsCount` (default `14`)
    - `BackgroundJobs__StudyReminders__TriggerWindowMinutes` (default `15`)
    - `BackgroundJobs__StudyReminders__LateRunGraceMinutes` (default `0`)

In production, schedule **`POST …/api/jobs/streaks/run` every minute** (e.g. Google Cloud Scheduler) so streak freezes and streak loss are evaluated in each user’s configured time zone.
For reminders, schedule **`POST …/api/jobs/study-reminders/run` every 15 minutes**.

For **log correlation** between Cloud Scheduler, the jobs function, and **`POST /api/internal/...`** on the API host, configure the Scheduler HTTP target with optional headers such as **`X-Correlation-Id`** (a unique value per execution) and, when supported, **`traceparent`** or **`X-Cloud-Trace-Context`**. The function forwards these on outbound internal HTTP calls; the API records them for `/api/internal/**` requests. Set **`GOOGLE_CLOUD_PROJECT`** on both services (or `GoogleCloud:ProjectId` in configuration) so structured stdout logs can include **`logging.googleapis.com/trace`** for Cloud Logging.

## Study reminders API notes

- Users can configure one study reminder offset in `PATCH /api/users/me/settings` under `notificationPreferences.studyReminderMinutesBefore`.
  - `null` disables reminders.
  - Value is validated to range `0..1440`.
- Clients should register device tokens via `POST /api/users/me/devices` with payload:

```json
{
  "token": "fcm-device-token",
  "platform": "android"
}
```

## Study reminders verification

- Apply migrations (`dotnet ef database update --project src/Eduriam.Data --startup-project src/Eduriam.Api`).
- Register at least one device token using `POST /api/users/me/devices`.
- Complete several study sessions for the same user so `StudySessionStatistics` is populated.
- Set `notificationPreferences.studyReminderMinutesBefore` in `PATCH /api/users/me/settings`.
- Trigger the background job endpoint `POST /api/jobs/study-reminders/run` and verify:
  - one delivery row per user/day in `StudyReminderDeliveries`
  - no delivery when the user already started a session that local day
  - FCM push is emitted to registered tokens

## Development notes (important conventions)

- Routes are derived from controller names, and the project applies **kebab-case** to controller routes
- Use `BaseApiController` for user API and `BaseCmsApiController` for CMS API
- Expected “user errors” should throw `HandledException` and are returned as `ProblemDetails` by the global exception handler

For Cursor-specific repo conventions that help with implementation speed, see `.cursor/rules/conventions.mdc`.

