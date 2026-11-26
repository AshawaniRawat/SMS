# Staging deployment

## Architecture

- API: Railway service sourced from the immutable GHCR image selected by the workflow.
- Database: a staging-only Neon project or branch. Never reuse production credentials or run Respawn against it.
- Frontend: Cloudflare Pages Git integration with its production branch set to the staging branch and `VITE_API_BASE_URL` set to the staging API URL.
- Storage: a staging-only R2 bucket or prefix when object storage is implemented.
- Email: sandbox/test SMTP credentials and non-customer recipient controls.

Railway must store application runtime configuration, including `ConnectionStrings__DefaultConnection`, JWT settings, CORS origins, `AllowedHosts`, and email settings. Set `AllowedHosts` to the exact staging API host (or a reviewed semicolon-separated host list), and set `Database__ApplyMigrationsOnStartup=false`; GitHub Actions owns the single migration step. Configure Railway's health-check path as `/api/health` and give its read-only registry credential access to the GHCR package if it is private.

## Initial provider setup

1. Create separate Neon, Railway staging, and Cloudflare Pages resources.
2. Create the GitHub `staging` Environment, add its secrets/variables, and require approval. Store `STAGING_DATABASE_URL` as an Npgsql/ADO.NET connection string (`Host=...;Database=...;Username=...;Password=...;SSL Mode=Require`), not a browser URL.
3. In Railway, create the API service, runtime variables, domain, and health path. The first workflow deployment replaces its image source with the validated SHA image.
4. Connect Cloudflare Pages to the repository with root `SchoolERP/frontend`, build command `npm run build`, output `dist`, and a public `VITE_API_BASE_URL`.
5. Restrict backend CORS to the exact staging frontend origin. Never use credentialed wildcard CORS.

## Verification and rollback

The workflow performs a read-only health request. Afterward, verify the Pages deployment, CORS from the browser, login using a dedicated staging account, and structured logs without secrets.

If migration fails, the application is not changed. Inspect the artifact/log, fix forward, and rerun. If deployment or health fails, use Railway deployment history to restore the previously successful immutable image, then investigate startup logs. Do not automatically run EF `Down` migrations: a schema already used by the failed version should normally be forward-fixed or restored from a Neon branch/snapshot. Roll back Cloudflare Pages independently when only the frontend fails.
