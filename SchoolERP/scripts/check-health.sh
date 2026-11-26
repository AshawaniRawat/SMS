#!/usr/bin/env bash
set -euo pipefail

url="${1:?Usage: check-health.sh URL [attempts] [delay-seconds]}"
attempts="${2:-12}"
delay_seconds="${3:-10}"

[[ "$attempts" =~ ^[1-9][0-9]*$ ]] || { echo "Attempts must be a positive integer." >&2; exit 2; }
[[ "$delay_seconds" =~ ^[1-9][0-9]*$ ]] || { echo "Delay must be a positive integer." >&2; exit 2; }

for ((attempt = 1; attempt <= attempts; attempt++)); do
  if curl --fail --silent --show-error --max-time 10 "$url" >/dev/null; then
    echo "Health verification succeeded on attempt ${attempt}."
    exit 0
  fi
  if (( attempt < attempts )); then sleep "$delay_seconds"; fi
done

echo "Health verification failed after ${attempts} attempts." >&2
exit 1
