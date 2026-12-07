#!/usr/bin/env bash
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
cd "$ROOT"

echo "==> 1/3  Postgres (docker compose)"
docker compose up -d

echo "==> Waiting for Postgres..."
ready=0
for _ in $(seq 1 30); do
  if docker exec pm_postgres pg_isready -U pm_user -d password_manager_db >/dev/null 2>&1; then
    ready=1
    break
  fi
  sleep 1
done

if [[ "$ready" -ne 1 ]]; then
  echo "ERROR: Postgres did not become ready in time."
  exit 1
fi
echo "    Postgres is ready."

echo "==> 2/3  EF migrations"
dotnet ef database update \
  --project PasswordManager.Core \
  --startup-project PasswordManager.Api

echo "==> 3/3  API  →  http://localhost:5274"
echo "    Swagger   →  http://localhost:5274/swagger"
echo "    Ctrl+C stops the API (Postgres stays up; use ./stop.sh to stop it)."
echo
dotnet run --project PasswordManager.Api
