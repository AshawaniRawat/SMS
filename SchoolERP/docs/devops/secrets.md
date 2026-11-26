# Deployment secrets and variables

Configure these in the GitHub `staging` Environment. Values must never be committed or printed.

## Secrets

- `STAGING_DATABASE_URL`: staging-only Neon PostgreSQL connection used by the migration bundle, in Npgsql/ADO.NET key-value format rather than URI form.
- `RAILWAY_TOKEN`: Railway project/environment token with only the access needed to update the staging service.

`GITHUB_TOKEN` is supplied automatically for GHCR publishing and artifact access. Railway needs its own read-only GHCR credential in Railway when the package is private; do not reuse the Actions write token.

## Variables

- `RAILWAY_PROJECT_ID`: staging Railway project identifier.
- `RAILWAY_SERVICE_ID`: staging API service identifier.
- `RAILWAY_ENVIRONMENT_ID`: staging environment identifier or name.
- `STAGING_API_URL`: public API origin without a trailing slash.
- `STAGING_FRONTEND_URL`: Cloudflare Pages staging origin.

Runtime-only secrets belong in Railway: `ConnectionStrings__DefaultConnection`, `Jwt__SigningKey`, and SMTP credentials. Runtime non-secret settings include issuer/audience, exact `Cors__AllowedOrigins__0`, the staging API hostname in `AllowedHosts`, `Database__ApplyMigrationsOnStartup=false`, structured logging, and optional staging OpenAPI policy. Future R2 credentials must target a staging-only bucket.

All `VITE_*` values are public browser configuration, never secrets. Provider and GitHub environment secrets can be rotated without code changes.
