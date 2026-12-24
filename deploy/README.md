# Deploy

Containers, the local container stack, Kubernetes manifests and the delivery pipeline for the API, the MCP host, the migrations and the three portals. Nothing here holds a secret. Everything the cluster or registry needs from the owner is in [OWNER-REQUESTS.md](../docs/requests/OWNER-REQUESTS.md) (R-22 to R-27).

| Folder | What it holds |
|--------|---------------|
| `docker/` | Dockerfiles for `matrimony-api`, `matrimony-mcp`, `matrimony-migrator` and one `portal.Dockerfile` for all three portals, plus the nginx site and the migration scripts |
| `compose/` | A local stack: SQL Server, Redis, migrator, API, MCP and the portals |
| `k8s/base/` | Deployments, Services, HPAs, PDBs, the migration Job, ExternalSecrets, NetworkPolicies and the Gateway API traffic layer |
| `k8s/components/` | `hostnames` (fills every hostname from one local ConfigMap per overlay) and `http-health-probes` (switches probes to HTTP once the API has health endpoints) |
| `k8s/overlays/{dev,staging,prod}` | Namespace, hostnames, image names, secret store, certificate issuer, replica ranges and per-environment settings |
| `scripts/` | `validate.sh` (render, schema-check and compose-check) and `deploy.sh` (staged rollout used by CI) |
| `../.github/workflows/` | `pipeline.yml` (build, test, scan, push, deploy) and `deploy-environment.yml` (one environment) |

## Images

| Image | Build stage | Runtime | User | Port |
|-------|-------------|---------|------|------|
| `matrimony-api` | `dotnet/sdk:10.0.405-noble` | `dotnet/aspnet:10.0.16-noble-chiseled-extra` (no shell, ICU and tzdata included) | 1654 `app` | 8080 |
| `matrimony-mcp` | same | same | 1654 | 8080 |
| `matrimony-migrator` | SDK plus `dotnet-ef` 10.0.15 | `dotnet/aspnet:10.0.16-noble` (needs a shell for the runner script) | 1654 | none |
| `matrimony-<portal>` | `node:24.24.0-alpine3.24`, `expo export --platform web` | `nginxinc/nginx-unprivileged:1.30.6-alpine3.24` | 101 | 8080, `/healthz` |

- Every base image is pinned to an exact tag. CI pins the deployed images by digest.
- `appsettings.Development.json` is deleted from the published output, so the development JWT key never ships in an image. Configuration comes from environment variables (ConfigMap and Secret).
- The portal image takes `PORTAL` (`public-portal`, `data-entry-portal`, `metadata-portal`) and `EXPO_PUBLIC_API_URL`. CI builds with an empty URL, so the web build calls `/api` on its own host and the same image is promoted from dev to production. The Gateway sends `/api` on every portal host to the API.
- The migrator builds one EF Core migration bundle per brick and system (21 today, in folder order: bricks 01-20, then systems) and applies them in that order with `MATRIMONY_CONNECTION_STRING`.

Build one image locally from the repository root:

```bash
docker build -f deploy/docker/api.Dockerfile -t matrimony-api:local .
docker build -f deploy/docker/portal.Dockerfile --build-arg PORTAL=public-portal -t matrimony-public-portal:local .
```

## Local stack (Docker Compose)

```bash
cp deploy/compose/.env.example deploy/compose/.env
# set MSSQL_SA_PASSWORD (SQL Server policy: 8+ chars, 3 of upper/lower/digit/symbol)
# set JWT_SIGNING_KEY, e.g. openssl rand -base64 48
docker compose -f deploy/compose/docker-compose.yml up --build
```

| Service | Address |
|---------|---------|
| API | http://localhost:5001 (Swagger at `/swagger`, because the stack runs as Development) |
| MCP | http://localhost:5002/mcp |
| Public, Data Entry, Metadata portals | http://localhost:8081, 8082, 8083 |
| SQL Server | `localhost,14333` (user `sa`) |
| Redis | `localhost:6379` (SignalR backplane; `Integrations:Cache` stays `Memory`) |

The API runs with `Integrations__Realtime=SignalR` and the Redis backplane; MCP runs with realtime off. Every port is bound to 127.0.0.1. The migrator runs first and the API starts only after it succeeds. The OTP is returned in the response, as in local development. `deploy/compose/.env` is git-ignored.

## Kubernetes

Cluster add-ons the manifests expect (owner request R-23): Gateway API CRDs and **Envoy Gateway** (GatewayClass `envoy`, proxies in `envoy-gateway-system`, global rate limiting backed by Redis), **cert-manager** with the Gateway API integration and ClusterIssuers `matrimony-letsencrypt` and `matrimony-letsencrypt-staging`, **External Secrets Operator** with one ClusterSecretStore per environment, a CNI that enforces NetworkPolicies, and metrics-server for the HPAs.

```bash
bash deploy/scripts/validate.sh
kubectl kustomize deploy/k8s/overlays/dev
```

### Traffic controller

The traffic controller is the Gateway API (`Gateway` plus `HTTPRoute`s) with Envoy Gateway policies, not an `Ingress`. The cycle 1 rules need a POST-only, per-user limit on photo requests. NGINX Ingress can express that only through configuration snippets, which are disabled by default, and the community ingress-nginx controller is retired.

| Rule | Where |
|------|-------|
| TLS on every host, HTTP redirects to HTTPS, TLS 1.2 minimum | `Gateway` listeners (certificates by cert-manager), `matrimony-https-redirect`, `ClientTrafficPolicy` |
| Hosts | `api.`, `www.` (Public), `bureau.` (Data Entry), `control.` (Metadata), set per overlay in `hostnames.yaml` |
| `/api` and `/hubs` on every host go to the API; `/` on each portal host goes to its portal | `routes.yaml` |
| `Cache-Control: no-store` and `Pragma: no-cache` on every API response, so no shared proxy caches authenticated data or photo content | `ResponseHeaderModifier` on all API routes |
| CORS for the three portal origins with credentials, `If-Match`, `Idempotency-Key`, `X-Client-Platform`, `X-Tenant-Id` | `SecurityPolicy matrimony-api-cors` |
| WebSockets on `/hubs`: see [Realtime](#realtime) | `matrimony-api-realtime` |
| 600 requests a minute per client IP on the API | `BackendTrafficPolicy matrimony-api-rate-limit` |
| 20 a minute per client IP on OTP, login, registration and password routes | `matrimony-api-sign-in-rate-limit` |
| 30 POST a minute per user (per bearer token) on `/api/profiles/.../photo-requests`, plus 60 a minute per IP | `matrimony-api-photo-requests-rate-limit` |
| MCP is never exposed | no route; its pods accept no ingress |

The API's own CORS list (`Cors:PortalOrigins`) stays empty in the cluster, so CORS headers are added once, by the Gateway. Per-IP limits need the real client address: if the cloud load balancer hides it, configure client IP detection or proxy protocol on the Envoy proxy (R-23).

### Realtime

The API serves the SignalR hub `/hubs/realtime`. Clients use WebSockets only with `skipNegotiation`, so there is no sticky routing.

| Concern | Setting |
|---------|---------|
| Route | `HTTPRoute matrimony-api-realtime`, PathPrefix `/hubs` on all four hosts, request timeout `0s`, `Cache-Control: no-store`, the same CORS policy as the API. Envoy Gateway allows the WebSocket upgrade by default |
| Timeouts | `connectionIdleTimeout: 15m`; the server sends a keep-alive every 15 seconds, so open connections are never idle |
| Connect limit | 30 a minute per client IP, then 429. Users behind one NAT address share it; clients back off and poll meanwhile |
| Token in logs | `EnvoyProxy matrimony-proxy` writes access logs with `REQ_WITHOUT_QUERY`, so `access_token` never appears. In the API image `Microsoft.AspNetCore` logs at `Warning`, so request lines are not logged; do not lower that category |
| Backplane | `Integrations__RealtimeBackplane=Redis` in every overlay (all can run 2 or more API pods), using `ConnectionStrings__Redis`; egress on 6379 and 6380 is allowed. The API stops at startup if the connection string is missing. MCP sets `Realtime=None` |
| Drain | `preStop` 10 s, shutdown timeout 15 s, grace period 30 s. Clients of a stopped pod reconnect with jittered backoff and resync |
| Scaling | About 20 KB per connection, at most 5,000 per pod. API memory is 640Mi/1280Mi (prod 896Mi/1792Mi). The HPA stays on CPU and memory; it does not balance or count connections |
| Kill switch | Set `Integrations__Realtime=None` and restart the API; portals poll |

`matrimony-proxy` is referenced by the Gateway through `infrastructure.parametersRef`. It takes the place of any `EnvoyProxy` settings on the `GatewayClass`, so put cluster-specific proxy settings (for example the client IP setup of R-23) into this resource. The deploy service account needs rights on `envoyproxies`.

Verify after the first cluster deploy: a `wss://api.<domain>/hubs/realtime` connection stays open for 30 minutes, the gateway log line for it has no `access_token`, and the 31st connect in a minute gets 429.

### Workloads and resources

| Workload | Requests / limits | HPA (dev, staging, prod) | PDB |
|----------|-------------------|--------------------------|-----|
| API | 250m/640Mi to 1 CPU/1280Mi (prod 500m/896Mi to 2 CPU/1792Mi) | 1-2, 2-4, 3-10 on CPU 70% and memory 80% | maxUnavailable 1 |
| MCP | 100m/256Mi to 500m/512Mi | 1-1, 1-2, 1-2 | maxUnavailable 1 |
| Each portal | 25m/32Mi to 200m/128Mi | 1-2, 2-3, 2-6 (Public) | maxUnavailable 1 |

- Every pod runs as non-root with a read-only root filesystem, no capabilities, no privilege escalation, `RuntimeDefault` seccomp and no service-account token. Namespaces enforce the `restricted` Pod Security Standard.
- NetworkPolicies deny everything by default, then allow DNS, Gateway-to-API and Gateway-to-portal traffic on 8080, and egress from API, MCP and migrator to SQL Server (1433), Redis (6379, 6380) and HTTPS (443).
- Background jobs run in process in every API pod (`Integrations:BackgroundJobs = InProcess`). Cycle 1 confirms they are idempotent, so no CronJob is needed. When Hangfire or a worker deployment arrives, give it its own requests, limits and a PDB, and make only one replica run schedules.
- Uploaded files use `LocalDisk` on an `emptyDir`. They are lost when a pod restarts and are not shared between replicas. Use the Azure Blob adapter (R-06) before real members upload photos or documents.

### Probes

The API and MCP hosts have no health endpoint yet, so their probes are TCP checks. When the hosts map `/health/live` (process up) and `/health/ready` (database reachable), add `../../components/http-health-probes` to each overlay's `components`. Portals already probe `/healthz`.

### Secrets

Secrets reach the cluster only through `ExternalSecret`s:

| Kubernetes Secret | Key | Remote secret name |
|-------------------|-----|--------------------|
| `matrimony-app-secrets` | `ConnectionStrings__Matrimony` | `matrimony-sql-app-connection` (runtime login: read and write, no DDL) |
| | `ConnectionStrings__Redis` | `matrimony-redis-connection` |
| | `Jwt__SigningKey` | `matrimony-jwt-signing-key` (at least 48 random bytes, different per environment) |
| `matrimony-migrator-secrets` | `MATRIMONY_CONNECTION_STRING` | `matrimony-sql-migrator-connection` (migration login with DDL rights) |

### Migrations and rollout

Migrations never run in the API pods (`Database__ApplyMigrationsOnStartup=false`). `deploy/scripts/deploy.sh <overlay> <namespace>` deploys in three stages, chosen by the `matrimony.io/deploy-stage` label:

1. `prerequisites`: namespace, service accounts, ConfigMap, ExternalSecrets and NetworkPolicies. It then waits until the ExternalSecrets are Ready.
2. `migrations`: deletes the previous Job, applies `matrimony-migrations` with the new migrator image and waits. If the Job fails, it prints the logs and stops; the running version is untouched.
3. `workloads`: Deployments, Services, HPAs, PDBs, Gateway, routes and policies, then waits for every rollout.

Migrations are additive (cycle 1 plan, section 6), so rolling back means redeploying the previous digests. Roll back consumers (Search) before implementers, and prefer turning a feature off with its flag.

## CI/CD (`.github/workflows/`)

`pipeline.yml` runs on pull requests, on pushes to `main` and on demand:

1. `backend`: `dotnet build Matrimony.sln -warnaserror` and `dotnet test`.
2. `frontend`: `npm ci`, `npm run typecheck`, `npm run check:rules`.
3. `manifests`: `deploy/scripts/validate.sh` (kustomize, kubeconform with CRD schemas, compose config) and a Trivy misconfiguration scan of `deploy/`.
4. `images` (matrix of six): build, Trivy vulnerability scan (CRITICAL and HIGH with a fix available fail the job), then on `main` only push `sha-<commit>` and `main` tags with SBOM and provenance.
5. `deploy-dev`, then `deploy-staging`, then `deploy-production`, through `deploy-environment.yml`. It pins every image by digest in the overlay, connects with the environment's `KUBE_CONFIG` secret and runs `deploy.sh`.

Every action is pinned to a commit SHA.

GitHub settings the owner creates (R-22, R-24):

| Setting | Scope | Value |
|---------|-------|-------|
| Environments `dev`, `staging`, `production` | repository | `production` needs required reviewers; `staging` and `production` allow only `main` |
| `KUBE_CONFIG` | environment secret | base64 kubeconfig of a deploy service account limited to that environment's namespace |
| `IMAGE_REGISTRY` | variable, optional | e.g. `myregistry.azurecr.io/matrimony`; default `ghcr.io/<owner>` |
| `IMAGE_REGISTRY_HOST`, `IMAGE_REGISTRY_USERNAME` | variables, optional | only for a registry other than GHCR |
| `IMAGE_REGISTRY_PASSWORD` | secret, optional | only for a registry other than GHCR; GHCR uses `GITHUB_TOKEN` |
