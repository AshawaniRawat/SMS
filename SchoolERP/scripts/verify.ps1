$ErrorActionPreference = 'Stop'
Write-Host 'Docker is required; Testcontainers starts disposable PostgreSQL automatically. Set SCHOOLERP_TEST_SKIP_CONTAINERS=true only for an intentional non-container check.'
Push-Location "$PSScriptRoot/../backend"
try { dotnet restore; if ($LASTEXITCODE) { throw 'Restore failed' }; dotnet build --no-restore; if ($LASTEXITCODE) { throw 'Build failed' }; dotnet test --no-build; if ($LASTEXITCODE) { throw 'Tests failed' } } finally { Pop-Location }
Push-Location "$PSScriptRoot/../frontend"
try { npm ci; if ($LASTEXITCODE) { throw 'Install failed' }; npm run build; if ($LASTEXITCODE) { throw 'Frontend build failed' } } finally { Pop-Location }
