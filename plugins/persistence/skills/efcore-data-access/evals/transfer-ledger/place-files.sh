#!/usr/bin/env bash
set -eu
if [[ -n "$(ls -A .)" ]]; then
  echo "Choose an empty fixture directory." >&2
  exit 2
fi
cp -R "$(dirname "$0")/files/." .
