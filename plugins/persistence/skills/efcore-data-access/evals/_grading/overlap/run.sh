#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
scratch=$(mktemp -d)
trap 'rm -rf "$scratch"' EXIT
cp Program.cs Overlap.csproj "$scratch/"
cd "$scratch"
dotnet run --project Overlap.csproj --configuration Release
