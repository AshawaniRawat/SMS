# Database migrations

Create and review migrations from `SchoolERP/backend` using the pinned local tool:

```powershell
dotnet tool restore
dotnet ef migrations add MeaningfulName --project src/SchoolERP.Infrastructure --startup-project src/SchoolERP.Api
dotnet ef migrations has-pending-model-changes --project src/SchoolERP.Infrastructure --startup-project src/SchoolERP.Api
dotnet ef migrations script --idempotent --project src/SchoolERP.Infrastructure --startup-project src/SchoolERP.Api --output migration.sql
```

Commit the migration and model snapshot, but not locally generated SQL or bundles. CI repeats the pending-model check, generates idempotent SQL, scans for `DROP TABLE`, `DROP COLUMN`, and `TRUNCATE`, and uploads the SQL and Linux EF bundle. The scan is a review signal, not proof that a migration is safe.

Staging downloads the bundle and non-secret `appsettings.json` produced by the successful CI run, then supplies its separate connection string at runtime. CI scans newly changed migration operations rather than historical idempotent SQL; a destructive-operation match blocks automatic deployment. A reviewer must inspect the complete SQL artifact, create a Neon branch/snapshot, and manually confirm the staging deployment. Migration failure stops rollout.

For production evolution, use expand-contract: add compatible schema, deploy compatible code, backfill, switch usage, and remove old schema in a later reviewed release. Never generically down-migrate during rollback because `Down` operations can lose data.
