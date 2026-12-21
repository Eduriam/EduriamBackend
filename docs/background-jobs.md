# Background jobs

`src/Eduriam.BackgroundJobs` exposes `POST /api/jobs/{job}/run`.

Environment variable nesting uses `__`.

## Tournaments job

Required settings:

- `ConnectionStrings__eduriamdb`
- `BackgroundJobs__TournamentSchedule__TimeZoneId`
- `BackgroundJobs__TournamentSchedule__ActiveWeekDurationHours` (default `164`)
- `BackgroundJobs__TournamentSlots__DefaultPromotionSlots`
- `BackgroundJobs__TournamentSlots__DefaultDemotionSlots`
- `BackgroundJobs__TournamentSlots__BottomLeaguePromotionSlots`
- `BackgroundJobs__TournamentSlots__BottomLeagueDemotionSlots`
- `BackgroundJobs__TournamentSlots__TopLeaguePromotionSlots`
- `BackgroundJobs__TournamentSlots__TopLeagueDemotionSlots`

Internal API credentials can be provided either via:

- `BackgroundJobs__InternalApi__BaseUrl`
- `BackgroundJobs__InternalApi__ClientId`
- `BackgroundJobs__InternalApi__ClientSecret`

or via `AppSecretsJson.InternalApi` (`baseUrl`, `clientId`, `clientSecret`).
Base URL stays in `BackgroundJobs__InternalApi__BaseUrl` / appsettings; `AppSecretsJson.InternalApi` contains only `clientId` and `clientSecret`.

Settlement call is `POST /internal-api/tournaments/settlement` with internal bearer token. Caller must exist in `ExternalApiClient` with `Type = Internal`.

## Streaks job

Required:

- `ConnectionStrings__eduriamdb`

Runs Dapper/Postgres logic only in `StreaksJobHandler`.

## Study reminders job

Required:

- `ConnectionStrings__eduriamdb`
- `BackgroundJobs__StudyReminders__FirebaseServiceAccountJson`

Optional tuning:

- `BackgroundJobs__StudyReminders__RecentSessionsCount` (default `14`)
- `BackgroundJobs__StudyReminders__TriggerWindowMinutes` (default `15`)
- `BackgroundJobs__StudyReminders__LateRunGraceMinutes` (default `0`)

## Scheduler guidance

- Schedule `POST /api/jobs/streaks/run` every minute.
- Schedule `POST /api/jobs/reminders/run` every 15 minutes.
- Schedule `POST /api/jobs/tournaments/run` every 15 minutes.

For correlation across scheduler, jobs function, and internal API calls, forward headers such as `X-Correlation-Id` and `traceparent` (or `X-Cloud-Trace-Context`) and configure `GOOGLE_CLOUD_PROJECT` (or `GoogleCloud:ProjectId`) for trace-linked logging.
