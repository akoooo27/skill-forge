#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
case ${1:-both} in
  sqlite|postgres|both) ;;
  *) echo 'Usage: run.sh [sqlite|postgres|both]' >&2; exit 2 ;;
esac
work=$(mktemp -d)
container=
cleanup() {
  if [[ -n "$container" ]]; then docker rm -f "$container" >/dev/null; fi
  rm -rf "$work"
}
trap cleanup EXIT
cp ./*.cs ./*.csproj "$work/"
cd "$work"
dotnet build Lab.csproj --nologo -c Release
dotnet list Lab.csproj package --include-transitive | grep -E 'EntityFrameworkCore|Npgsql|SQLitePCLRaw'
if [[ ${1:-both} != postgres ]]; then dotnet bin/Release/net11.0/Lab.dll sqlite; fi
if [[ ${1:-both} != sqlite ]]; then
  export POSTGRES_PASSWORD
  POSTGRES_PASSWORD=$(openssl rand -hex 24)
  container=$(docker run -d --rm -e POSTGRES_PASSWORD -p 127.0.0.1::5432 postgres:18.6)
  for i in {1..60}; do
    if docker exec "$container" pg_isready -h 127.0.0.1 -U postgres >/dev/null; then break; fi
    sleep 1
  done
  port=$(docker port "$container" 5432/tcp | cut -d: -f2)
  dotnet bin/Release/net11.0/Lab.dll postgres "$port"
fi
