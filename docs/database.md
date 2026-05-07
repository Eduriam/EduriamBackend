# Database and migrations

Database provider is PostgreSQL.

Connection string key:

- `ConnectionStrings:eduriamdb`

Migrations are in `src/Eduriam.Data/Migrations/`.

## Add a migration

```bash
dotnet ef migrations add <Name> --project src/Eduriam.Data --startup-project src/Eduriam.Api
```

## Apply migrations

```bash
dotnet ef database update --project src/Eduriam.Data --startup-project src/Eduriam.Api
```

The API also runs `MigrateAsync()` on startup.
