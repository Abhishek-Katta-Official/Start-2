#!/usr/bin/env bash
set -euo pipefail

repository_root="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
output="$(mktemp -d)"
trap 'rm -rf "$output"' EXIT
kubernetes_version="${KUBERNETES_VERSION:-1.33.0}"
crd_catalog='https://raw.githubusercontent.com/datreeio/CRDs-catalog/main/{{.Group}}/{{.ResourceKind}}_{{.ResourceAPIVersion}}.json'

for overlay in dev staging prod; do
  echo "== rendering $overlay"
  kubectl kustomize "$repository_root/deploy/k8s/overlays/$overlay" > "$output/$overlay.yaml"
done

extract_document() {
  awk -v kind="kind: $2" -v name="  name: $3" '
    function flush() { if (has_kind && has_name) printf "%s", body; body = ""; has_kind = 0; has_name = 0 }
    /^---$/ { flush(); next }
    { body = body $0 "\n"; if ($0 == kind) has_kind = 1; if ($0 == name) has_name = 1 }
    END { flush() }
  ' "$1"
}

require_line() {
  extract_document "$1" "$2" "$3" | grep -qE -- "$4" || { echo "$(basename "$1"): $2 $3 is missing: $4" >&2; exit 1; }
}

for overlay in dev staging prod; do
  rendered="$output/$overlay.yaml"
  require_line "$rendered" HTTPRoute matrimony-api-realtime 'value: /hubs$'
  require_line "$rendered" HTTPRoute matrimony-api-realtime 'request: 0s$'
  require_line "$rendered" BackendTrafficPolicy matrimony-api-realtime 'connectionIdleTimeout: 15m$'
  require_line "$rendered" BackendTrafficPolicy matrimony-api-realtime 'requests: 30$'
  require_line "$rendered" SecurityPolicy matrimony-api-cors 'name: matrimony-api-realtime$'
  require_line "$rendered" EnvoyProxy matrimony-proxy 'REQ_WITHOUT_QUERY'
  require_line "$rendered" NetworkPolicy matrimony-backend-egress 'port: 6379$'
  require_line "$rendered" NetworkPolicy matrimony-backend-egress 'port: 6380$'
  grep -q 'Integrations__RealtimeBackplane: Redis$' "$rendered" || { echo "$overlay: Redis backplane is not set" >&2; exit 1; }
done
echo "== realtime rules are present in every overlay"

if command -v kubeconform > /dev/null; then
  kubeconform -strict -summary -kubernetes-version "$kubernetes_version" \
    -schema-location default -schema-location "$crd_catalog" "$output"/*.yaml
elif docker info > /dev/null 2>&1; then
  MSYS_NO_PATHCONV=1 docker run --rm -v "$output:/work:ro" ghcr.io/yannh/kubeconform:v0.7.0 \
    -strict -summary -kubernetes-version "$kubernetes_version" \
    -schema-location default -schema-location "$crd_catalog" /work/dev.yaml /work/staging.yaml /work/prod.yaml
else
  echo "kubeconform is missing and docker is not running; schema check skipped" >&2
fi

env MSSQL_SA_PASSWORD=validate JWT_SIGNING_KEY=validate \
  docker compose -f "$repository_root/deploy/compose/docker-compose.yml" config --quiet
echo "== compose file is valid"
