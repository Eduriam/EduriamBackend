# Configuration

API configuration is read from `src/Eduriam.Api/appsettings.json` and environment overrides (`appsettings.Development.json`, env vars, user secrets).

Use user secrets for local development for `src/Eduriam.Api/Eduriam.Api.csproj`.

## Required (core API)

- `ConnectionStrings:eduriamdb` - PostgreSQL connection string
- `Jwt:Key` - signing key for API access/refresh tokens
- `CmsApiJwt:Key` - signing key for CMS bearer tokens
- `InternalApiJwt:Key` - signing key for Internal bearer tokens

## Common settings

- `Jwt:Issuer`, `Jwt:Audience`, `Jwt:AccessTokenExpirationMinutes`, `Jwt:RefreshTokenExpirationMinutes`
- `CmsApiJwt:Issuer`, `CmsApiJwt:Audience`, `CmsApiJwt:TokenExpirationMinutes`
- `InternalApiJwt:Issuer`, `InternalApiJwt:Audience`, `InternalApiJwt:TokenExpirationMinutes`
- `Frontend:*` (redirect URLs)
- `GoogleAuth:*` (external auth flow)

## Secrets via `AppSecretsJson`

The API supports loading a JSON blob from `AppSecretsJson`.

Supported keys include:

- `GoogleAuth.ClientId` -> `GoogleAuth:ClientId`
- `GoogleAuth.ClientSecret` -> `GoogleAuth:ClientSecret`
- `GoogleAuth.RedirectUri` -> `GoogleAuth:RedirectUri`
- `Auth.JwtKey` -> `Jwt:Key`
- `Auth.CmsApiJwtKey` -> `CmsApiJwt:Key`
- `Auth.InternalApiJwtKey` -> `InternalApiJwt:Key` (optional)
- `Auth.MailingApiKeys` -> `EmailSettings:ApiKey`
- `Subscription.StripeApiKey` -> `Subscription:StripeApiKey`
- `Subscription.WebhookSecret` -> `Subscription:WebhookSecret`
- `Subscription.PriceId` -> `Subscription:PriceId`
- `FirebaseServiceAccountJson` (root) is used directly for push notifications (not mapped into `IConfiguration`)
- `InternalApi` object (`baseUrl`, `clientId`, `clientSecret`) for background jobs configuration merge

`GoogleAuthJson` remains supported as a legacy fallback for Google-only overrides.

## Optional integrations

- `EmailSettings:*`
- `Subscription:*`
- Stripe related:
  - `Subscription:StripeApiKey`
  - `Subscription:WebhookSecret`
  - `Subscription:PriceId`
