#!/usr/bin/env bash
set -euo pipefail

source_root="${1:?source root}"
output_root="${2:?output folder}"
mkdir -p "$output_root"

order=0
for layer in Bricks Systems; do
  for folder in "$source_root"/src/"$layer"/*/; do
    name="$(basename "$folder" | sed -E 's/^[0-9]+\.//')"
    project="$folder/Matrimony.$name.Infrastructure"
    [ -d "$project/Persistence/Migrations" ] || continue
    order=$((order + 1))
    bundle="$(printf '%02d' "$order")-$name"
    echo "== bundling $name as $bundle"
    dotnet ef migrations bundle \
      --project "$project" \
      --startup-project "$project" \
      --context "${name}DbContext" \
      --configuration Release \
      --target-runtime linux-x64 \
      --output "$output_root/$bundle" \
      --force
  done
done

ls -1 "$output_root" > "$output_root/ORDER"
echo "built $order bundles"
