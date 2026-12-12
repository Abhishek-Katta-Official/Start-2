#!/usr/bin/env bash
set -euo pipefail

overlay="${1:?usage: deploy.sh <overlay directory> <namespace>}"
namespace="${2:?usage: deploy.sh <overlay directory> <namespace>}"
migration_timeout_seconds="${MIGRATION_TIMEOUT_SECONDS:-1800}"
rollout_timeout="${ROLLOUT_TIMEOUT:-600s}"
rendered="$(mktemp)"
trap 'rm -f "$rendered"' EXIT

apply_stage() {
  echo "== applying stage $1"
  kubectl apply --server-side --force-conflicts --field-manager=matrimony-deploy \
    -f "$rendered" -l "matrimony.io/deploy-stage=$1"
}

wait_for_migrations() {
  local waited=0
  while [ "$waited" -lt "$migration_timeout_seconds" ]; do
    local succeeded failed
    succeeded="$(kubectl -n "$namespace" get job matrimony-migrations -o jsonpath='{.status.succeeded}')"
    failed="$(kubectl -n "$namespace" get job matrimony-migrations -o jsonpath='{.status.conditions[?(@.type=="Failed")].status}')"
    if [ "$succeeded" = "1" ]; then
      kubectl -n "$namespace" logs job/matrimony-migrations --tail=200 || true
      return 0
    fi
    if [ "$failed" = "True" ]; then
      echo "migration job failed; the rollout is stopped and the running version is untouched" >&2
      kubectl -n "$namespace" logs job/matrimony-migrations --tail=500 >&2 || true
      return 1
    fi
    sleep 10
    waited=$((waited + 10))
  done
  echo "migration job did not finish within ${migration_timeout_seconds}s" >&2
  return 1
}

kubectl kustomize "$overlay" > "$rendered"

apply_stage prerequisites
kubectl -n "$namespace" wait --for=condition=Ready externalsecret --all --timeout=300s

kubectl -n "$namespace" delete job matrimony-migrations --ignore-not-found --wait=true
apply_stage migrations
wait_for_migrations

apply_stage workloads
for deployment in $(kubectl -n "$namespace" get deployments -l app.kubernetes.io/part-of=matrimony -o name); do
  kubectl -n "$namespace" rollout status "$deployment" --timeout="$rollout_timeout"
done

echo "== deployed $overlay to $namespace"
