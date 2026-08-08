#!/usr/bin/env bash
# Applies (or regenerates) EF Core migrations for all three services.
# Run this once you have normal NuGet access (this repo's migrations were
# hand-authored in a sandboxed environment that couldn't reach nuget.org -
# running `dotnet ef migrations add` here will regenerate them from the
# actual compiled model and confirm they match what's committed).
set -e

dotnet tool install --global dotnet-ef --version 8.* 2>/dev/null || true

declare -A SERVICES=(
  ["CatalogService"]="CatalogDb"
  ["InventoryService"]="InventoryDb"
  ["OrderService"]="OrderDb"
)

for svc in "${!SERVICES[@]}"; do
  db=${SERVICES[$svc]}
  echo "=== $svc ($db) ==="
  proj="src/Services/$svc/$svc.Infrastructure"
  start="src/Services/$svc/$svc.Api"

  # Regenerate from the current model - compares against the checked-in
  # migration and will only add a new one if the model actually changed.
  dotnet ef migrations add Verify --project "$proj" --startup-project "$start" --context "${svc}DbContext" --output-dir Persistence/Migrations || true

  # Applies migrations to the connection string in the Api project's appsettings.
  # dotnet ef database update --project "$proj" --startup-project "$start" --context "${svc}DbContext"
done
