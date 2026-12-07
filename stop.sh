#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
cd "$ROOT"

echo "==> Stopping Postgres (docker compose down)"
docker compose down

echo "Done. If the API is still running in another terminal, press Ctrl+C there."
