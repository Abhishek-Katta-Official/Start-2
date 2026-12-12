#!/usr/bin/env bash
set -euo pipefail

: "${MATRIMONY_CONNECTION_STRING:?MATRIMONY_CONNECTION_STRING must be set}"
bundle_root="${BUNDLE_ROOT:-/migrations}"

while read -r bundle; do
  [ "$bundle" = "ORDER" ] && continue
  echo "== applying $bundle"
  "$bundle_root/$bundle"
done < "$bundle_root/ORDER"

echo "all migrations applied"
