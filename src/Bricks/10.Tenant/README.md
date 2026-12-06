# 10 - Tenant

**Group:** Bureau Network
**Main entity:** `BureauTenant`
**REST route:** `/api/tenants`
**MCP tool prefix:** `tenant_`

## Responsibility

The bureau organisation boundary: tenant lifecycle (Provisioning, Active, Suspended, ClosurePending, Closed), platform-only provisioning, owner and staff invitations, tenant users, status history and audit, tenant events, and the request tenant resolution that feeds the EF Core global query filters.

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md). Spec: [docs/specs/10-tenant.md](../../../docs/specs/10-tenant.md). Gaps: [docs/gaps/tenant-brick.md](../../../docs/gaps/tenant-brick.md).

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Tenant.Domain` | `Entities/` (`BureauTenant`, `TenantStatusHistory`, `TenantAuditEntry`, `TenantProvisioningJob`, `TenantInvitation`, `TenantUser`, `TenantOutboxMessage`), `Enums/`, `Events/`, `Values/`, `Rules/` (`TenantLifecycle`, `TenantCodeRules`, `TenantDetailsRules`, `TenantReadiness`, `ProvisioningPlan`, `InvitationTokens`, `InvitationRules`, `TenantScopeRules`, `TenantVersionRules`, `TenantPermissions`, `TenantErrors`), `Repositories/` | SharedKernel |
| `Matrimony.Tenant.Models` | `ValueObjects/` | none |
| `Matrimony.Tenant.DTOs` | `Requests/`, `Responses/` | none |
| `Matrimony.Tenant.BusinessLogicServices` | `Interfaces/`, `Services/`, `Helpers/`, `Mappers/`, `TenantBusinessLogicRegistration` | Domain, Models, DTOs, Integrations.Abstractions |
| `Matrimony.Tenant.Infrastructure` | `Persistence/TenantDbContext` (schema `tenant`), `Configurations/`, `Migrations/`, `TenantOutboxCollector`, `Repositories/` | Domain, DataLayer |
| `Matrimony.Tenant.Api` | `Endpoints/`, `TenantApiRegistration` | BusinessLogicServices, DTOs, Infrastructure, Endpoints |
| `Matrimony.Tenant.Mcp` | `Tools/`, `TenantMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

## REST endpoints

Every route needs a signed-in user; the service also checks the permission and the caller's tenant scope.

| Method | Route | Authority | Service method |
|--------|-------|-----------|----------------|
| GET | `/api/tenants` | signed in | `IBureauTenantService.ListActiveAsync` (public summary) |
| GET | `/api/tenants/{id}` | signed in | `IBureauTenantService.FindAsync` (public summary) |
| GET | `/api/tenants/statistics` | Staff | `CalculateStatisticsAsync` |
| GET | `/api/tenants/manage?status=` | `TENANT.VIEW.PLATFORM`, platform scope | `ITenantAdministrationService.ListAsync` |
| GET | `/api/tenants/current` | `TENANT.VIEW.OWN` | `ReadCurrentAsync` (tenant from the resolved context) |
| GET | `/api/tenants/{id}/details` | `TENANT.VIEW.PLATFORM` or `TENANT.VIEW.OWN` in scope | `ReadDetailsAsync` |
| PUT | `/api/tenants/{id}` | `TENANT.UPDATE` in scope | `UpdateAsync` (`expectedVersion`) |
| GET | `/api/tenants/{id}/history`, `/audit`, `/provisioning` | view / `TENANT.AUDIT.VIEW` | `ListHistoryAsync`, `ListAuditAsync`, `ReadProvisioningAsync` |
| POST | `/api/tenants` | `TENANT.CREATE`, platform scope | `ITenantProvisioningService.CreateAsync` (`idempotencyKey`) |
| POST | `/api/tenants/{id}/provisioning/resume` | `TENANT.CREATE` | `ResumeAsync` |
| POST | `/api/tenants/{id}/activate`, `/suspend`, `/reactivate`, `/close`, `/closure/complete` | `TENANT.ACTIVATE` / `SUSPEND` / `REACTIVATE` / `CLOSE`, platform scope | `ITenantLifecycleService.ChangeStatusAsync` |
| GET | `/api/tenants/{id}/users`, `/invitations` | `TENANT.USER.VIEW` in scope | `ITenantMembershipService` |
| POST | `/api/tenants/{id}/invitations`, `/invitations/{invitationId}/resend` | `TENANT.USER.INVITE` in scope | `InviteAsync`, `ResendAsync` |
| POST | `/api/tenants/{id}/invitations/{invitationId}/revoke` | `TENANT.USER.MANAGE` in scope | `RevokeAsync` |
| POST | `/api/tenants/invitations/accept` | signed in, token | `AcceptAsync` (grants `TENANT_ADMIN` through `ITenantAccessGranter`) |

Errors: `tenant.not_found` 404, `tenant.forbidden` 403, `tenant.suspended` 403, `tenant.code_taken` / `invalid_transition` / `not_ready` / `concurrent_change` / `closed` / `conflict` 409, others 400.

## Provisioning

`POST /api/tenants` creates the tenant in `Provisioning` and a `TenantProvisioningJob` (unique idempotency key), then runs the steps in order, saving after each: owner invitation (reused if one is open), initial roles (system roles, no-op), configuration template (no-op until TEN-09), default branch (`IBranchProvisioner`, implemented by Branch; finds the tenant's first branch before creating one), subscription link (no-op until TEN-12), readiness check. A failing step marks the job `Failed` with the error code; `provisioning/resume` continues from that step. Sending the same idempotency key again returns the same tenant. Activation needs readiness: complete details, finished provisioning and an open invitation or active tenant user.

## Tenant resolution (all bricks)

The API host's `TenantResolutionMiddleware` (after authentication, before authorization) calls `ITenantContextResolver` (this brick) and stores a `TenantResolution`; `HttpTenantContext` exposes it as `ITenantContext.TenantId` for the global filters and `AuditingInterceptor`:

- anonymous requests, members and platform-scoped staff: platform scope (`null`);
- other staff: their default tenant (`IStaffScopeReader`), or a tenant chosen with the `X-Tenant-Id` header when their scope covers it (otherwise 403 `tenant.forbidden`);
- staff with no tenant: `Guid.Empty`, so tenant-scoped queries return nothing;
- a suspended or closed tenant: 403 `tenant.suspended` (platform staff may still select it).

Background jobs and hosted services run in their own scope and get platform scope; the MCP host keeps `PlatformTenantContext`.

## Events

Lifecycle changes raise `TenantDomainEvent`s that `TenantUnitOfWork` stores in `TenantOutboxMessages` in the same save. `TenantOutboxDispatcher` publishes `TenantEventEnvelope`s to every `ITenantEventSubscriber` (SharedKernel) after commit and in a daily sweep. Types: `TenantCreated`, `TenantActivated`, `TenantSuspended`, `TenantReactivated`, `TenantClosureRequested`, `TenantClosed`, `TenantUpdated`. Payloads carry code, type and statuses only.

## MCP tools

| Tool | Read-only | Service method |
|------|-----------|----------------|
| `tenant_list` | Yes | `ListActiveAsync` |
| `tenant_find` | Yes | `FindAsync` |
| `tenant_calculate_statistics` | Yes | `CalculateStatisticsAsync` |

Write operations are not exposed over MCP until the MCP host has authentication.

## Tests

`tests/Matrimony.Tenant.Tests`: lifecycle transitions and reasons, code and details validation, readiness, provisioning job steps and retries, invitation hashing and expiry, and tenant resolution including cross-tenant substitution.
