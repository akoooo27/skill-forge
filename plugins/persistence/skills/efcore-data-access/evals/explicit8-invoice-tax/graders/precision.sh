#!/usr/bin/env bash
# Supplementary regression only. Never connects to a host database.
set -euo pipefail
cd "$(dirname "$0")"
export POSTGRES_PASSWORD
POSTGRES_PASSWORD=$(openssl rand -hex 24)
container=$(docker run -d --rm -e POSTGRES_PASSWORD "postgres:${1:-18.6}")
trap 'docker rm -f "$container" >/dev/null' EXIT
for i in {1..60}; do
    if docker exec "$container" pg_isready -h 127.0.0.1 -U postgres >/dev/null; then break; fi
    sleep 1
done
docker exec "$container" psql -XAt -U postgres -c 'show server_version'
observed=$(docker exec -i "$container" psql -XAt -U postgres -v ON_ERROR_STOP=1 < precision.sql)
printf '%s\n' "$observed"
[[ "$observed" == 'aggregate division|10000000000000000001|100000000000000000.01|100000000000000000' ]]
# A later proposal relied on a specific built-in function. Probe the actual signature.
lookup=$(docker exec "$container" psql -XAt -U postgres -v ON_ERROR_STOP=1 \
    -c "SELECT to_regprocedure('round_even(numeric,integer)') IS NULL")
[[ "$lookup" == t ]]
echo 'No round_even(numeric,integer) in the default database'
