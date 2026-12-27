#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
work=$(mktemp -d)
trap 'rm -rf "$work"' EXIT
for version in 9.0.15 10.0.15; do
  mkdir "$work/$version"
  cp Program.cs Filter.csproj "$work/$version"
  (cd "$work/$version" && dotnet build -p:EfVersion="$version" && dotnet bin/Debug/net11.0/Filter.dll)
done
