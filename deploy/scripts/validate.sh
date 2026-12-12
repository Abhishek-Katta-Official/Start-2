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

if command -v kubeconform > /dev/null; then
  kubeconform -strict -summary -kubernetes-version "$kubernetes_version" \
    -schema-location default -schema-location "$crd_catalog" "$output"/*.yaml
elif command -v docker > /dev/null; then
  MSYS_NO_PATHCONV=1 docker run --rm -v "$output:/work:ro" ghcr.io/yannh/kubeconform:v0.7.0 \
    -strict -summary -kubernetes-version "$kubernetes_version" \
    -schema-location default -schema-location "$crd_catalog" /work/dev.yaml /work/staging.yaml /work/prod.yaml
else
  echo "kubeconform and docker are both missing; rendered only" >&2
fi

env MSSQL_SA_PASSWORD=validate JWT_SIGNING_KEY=validate \
  docker compose -f "$repository_root/deploy/compose/docker-compose.yml" config --quiet
echo "== compose file is valid"
