# CI/CD

## Workflows

`CI` runs for pull requests and pushes to `main`, `develop`, and the current `SMS_dev` branch. Its jobs are independent until image creation:

- `backend-build` restores with the pinned .NET SDK/tool manifest, builds the solution with warnings as errors, runs unit tests with coverage, checks for pending EF model changes, and creates migration SQL plus a Linux migration bundle.
- `integration-tests` verifies Docker, then runs the PostgreSQL Testcontainers suite. It never sets the explicit skip flag; Docker failure is a CI failure.
- `frontend-build` uses Node 22, `npm ci`, and the existing TypeScript/Vite production build. There are no lint or frontend-test scripts today, so CI does not invent no-op checks.
- `docker-build` waits for all validation jobs. Pull requests only build; a successful `main` push also publishes `ghcr.io/<owner>/schoolerp-api:sha-<full-commit>`.

CI has read-only repository permissions except for the image job's `packages: write`. PRs from forks receive no staging credentials. TRX/coverage, frontend `dist`, migration SQL, and the migration bundle are retained for 7–10 days.

`Deploy staging` starts only after successful `main` CI, or manually for a full commit SHA that already has a successful `main` CI run. It uses the `staging` GitHub Environment and serial concurrency. Configure required reviewers on that Environment.

The deployment verifies the immutable image and downloads the migration bundle from the same CI run. It applies migrations once, updates Railway's image source, and polls `/api/health` with bounded retries. Any failure stops the workflow. Cloudflare Pages should use Git integration, avoiding a second frontend deploy mechanism.

## Local validation

```powershell
dotnet restore backend/SchoolERP.sln
dotnet build backend/SchoolERP.sln -c Release --no-restore
dotnet test backend/tests/SchoolERP.UnitTests/SchoolERP.UnitTests.csproj -c Release --no-build
dotnet test backend/tests/SchoolERP.IntegrationTests/SchoolERP.IntegrationTests.csproj -c Release --no-build
npm ci --prefix frontend
npm run build --prefix frontend
docker build -t schoolerp-api:local .
```

Docker is required for integration tests and image validation. Recommended `main` protection requires pull requests and the `backend-build`, `integration-tests`, `frontend-build`, and `docker-build` checks, and disallows force pushes.
