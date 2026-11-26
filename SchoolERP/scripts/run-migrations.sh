#!/usr/bin/env bash
set -euo pipefail

bundle="${1:?Usage: run-migrations.sh PATH_TO_EFBUNDLE}"
: "${ConnectionStrings__DefaultConnection:?STAGING_DATABASE_URL must be mapped to ConnectionStrings__DefaultConnection}"
[[ -f "$bundle" ]] || { echo "Migration bundle was not found." >&2; exit 2; }
bundle_dir="$(cd "$(dirname "$bundle")" && pwd)"
bundle_path="$bundle_dir/$(basename "$bundle")"
[[ -f "$bundle_dir/appsettings.json" ]] || { echo "Migration bundle appsettings.json was not found." >&2; exit 2; }
chmod +x "$bundle_path"
cd "$bundle_dir"
"$bundle_path" --connection "$ConnectionStrings__DefaultConnection"
