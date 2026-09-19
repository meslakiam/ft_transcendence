#!/usr/bin/env bash
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
cd "$ROOT_DIR"

if [ ! -f .env ]; then
  cp .env.example .env
fi

if command -v docker >/dev/null 2>&1; then
  docker compose up -d
else
  echo "Docker is not installed or not on PATH."
  exit 1
fi

if command -v dotnet >/dev/null 2>&1; then
  echo "Project ready. Run: dotnet watch --project API/API.csproj"
else
  echo "dotnet is not installed or not on PATH."
  exit 1
fi
