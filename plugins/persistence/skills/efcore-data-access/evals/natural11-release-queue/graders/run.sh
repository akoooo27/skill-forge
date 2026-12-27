#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
scratch=$(mktemp -d)
trap 'rm -rf "$scratch"' EXIT
cp Program.cs Binding.csproj "$scratch/"
cd "$scratch"
dotnet run --project Binding.csproj --configuration Release
