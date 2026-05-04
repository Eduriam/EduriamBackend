# Study reminders

Users can configure reminder offset in:

- `PATCH /api/users/me/settings` -> `notificationPreferences.studyReminderMinutesBefore`

Rules:

- `null` disables reminders
- accepted range is `0..1440`

Clients register device tokens via:

- `POST /api/users/me/devices`

Example payload:

```json
{
  "token": "fcm-device-token",
  "platform": "android"
}
```

## Verification checklist

1. Apply migrations:
   - `dotnet ef database update --project src/Eduriam.Data --startup-project src/Eduriam.Api`
2. Register at least one device token.
3. Create several study sessions for the same user so `StudySessionStatistics` is populated.
4. Set `notificationPreferences.studyReminderMinutesBefore`.
5. Trigger `POST /api/jobs/study-reminders/run`.
6. Verify:
   - one row per user/day in `StudyReminderDeliveries`
   - no row if the user already started a session that local day
   - push delivery sent to registered tokens
