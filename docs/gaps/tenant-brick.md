# Tenant brick: gaps

This file compares "10. Tenant" ([docs/specs/10-tenant.md](../specs/10-tenant.md), read with [00-platform-baseline.md](../specs/00-platform-baseline.md)) and the brick's `REQUIREMENTS.md` with the code in `src/Bricks/10.Tenant`, the tenant plumbing in SharedKernel, DataLayer and the API host, the api-client and the Metadata Portal. The spec's stories are TEN-01 to TEN-15 (acceptance criteria TEN-001 to TEN-015). The P0 foundation (model, lifecycle, provisioning, tenant resolution, suspension, events, platform UI) is built; domains, branding, configuration, support access and closure workflow are not. Rough coverage: about 55 %.

Last reviewed: 2026-12-06.

## Decisions taken

| # | Decision | What the code does |
|---|----------|--------------------|
| 1 | Routes | `/api/tenants` instead of `/api/v1/tenants`. Project extensions: `GET /manage` (platform list), `GET /current` (own tenant from the resolved context), `GET /{id}/details` (full record; `GET /{id}` stays a public summary for the Public Portal), `GET /{id}/history`, `POST /{id}/provisioning/resume`, `POST /{id}/closure/complete`, `GET /{id}/invitations`, `POST /invitations/accept`. |
| 2 | Database | SQL Server, schema `tenant`, shared database with `TenantId` columns. Concurrency uses the platform `RowVersion` column (exposed as `version`, sent back as `expectedVersion`). |
| 3 | Error codes | `tenant.<reason>` through `BusinessRuleException`; mapped in the API host's `BusinessRuleStatusCodes`. Sign-in refusal is `identity.tenant_suspended` (403). |
| 4 | Frontend | Expo Metadata Portal `/tenants` instead of a React web app. |
| 5 | Vendors | The invitation token goes out only through `INotificationDispatcher` (template `tenant.invitation`, e-mail channel); the development adapter logs field names, never values. |
| 6 | Entity name | The aggregate is `BureauTenant`; the spec's `Tenant`. `Name` was renamed to `DisplayName` (column renamed, data kept). |
| 7 | Tenant roles and users | Roles and `UserTenantAccess` stay in Identity. Accepting an owner invitation calls `ITenantAccessGranter` (SharedKernel, implemented by Identity's `TenantAccessGranter`), which assigns `TENANT_ADMIN` at tenant scope and a default tenant access row (idempotent). Tenant keeps `TenantUser` as the membership record (`RoleAssignmentReference` = role code). |
| 8 | Requirement sources | The baseline spec won: types Bureau/Franchise/Agency/Enterprise/Internal and states Provisioning/Active/Suspended/ClosurePending/Closed. `jira/plan/brickRequirements.json` and `REQUIREMENTS.md` were updated. Old `Pending` rows become `Provisioning`, `Archived` become `Closed` (migration backfill). |
| 9 | Closure | `POST /{id}/close` moves to `ClosurePending`; `POST /{id}/closure/complete` moves to `Closed` only with `confirmExportAndRetention: true`. The export, retention and legal-hold workflow itself is not built (TEN-14). |
| 10 | Tenant resolution | Resolution is per request in the API host (`TenantResolutionMiddleware` + `HttpTenantContext`, Tenant's `TenantContextResolver`). Members and anonymous callers get platform scope (members can belong to several bureaus and browse every bureau's branches); staff without a tenant get `Guid.Empty`, which matches no row. Background jobs and hosted services get platform scope because they run in their own DI scope. The MCP host keeps `PlatformTenantContext` (no authentication there yet). |
| 11 | Provisioning steps without a provider | "Initial roles" is a no-op (system roles are global in Identity), "configuration template" waits for TEN-09 and "subscription link" waits for TEN-12; the steps exist so the job order matches the spec and can be filled in later. |
| 12 | Readiness | Activation requires valid details, a finished provisioning job (or none, for legacy tenants) and an open invitation or active tenant user. |

## What exists today

| Area | Status | Evidence |
|------|--------|----------|
| Tenant model (TEN-01) | Done | `Domain/Entities/BureauTenant.cs` (code, legal/display name, type, status, country, currency, time zone, culture, contact, registration reference, lifecycle timestamps, row version); unique index on `Code`; migration `TenantLifecycleAndProvisioning` with backfill; seeded Sri Lakshmi Marriage Bureau stays `Active` with the same id. |
| Status history and audit | Done | `TenantStatusHistory`, `TenantAuditEntry` (actor, reason, safe change summary of field names); `GET /{id}/history`, `GET /{id}/audit`. |
| Lifecycle (TEN-04) | Done | `Domain/Rules/TenantLifecycle.cs`, `Helpers/TenantLifecycleChanger.cs`; reason required for suspend/reactivate/close; readiness gate on activation; `expectedVersion` check. |
| Provisioning (TEN-02) | Done | `TenantCreator`, `ProvisioningRunner`, `ProvisioningStepExecutor`; idempotency key (unique), resumable steps, failure code and retry count, `IBranchProvisioner` for the default branch (Branch `BranchProvisioner`, finds before it creates). |
| Owner invitation (TEN-03) | Done | `TenantInvitation` stores a SHA-256 hash only; 7-day expiry; resend (new token), revoke, accept. |
| Tenant users (TEN-06) | Partial | `TenantUser` written on acceptance; unique current row per tenant/user; `GET /{id}/users`. No suspend/remove of tenant users yet. |
| Permissions | Done | 18 `TENANT.*` permissions in Identity's catalogue (migration `AddTenantPermissions`). Platform super admin has all; platform support has `VIEW.PLATFORM`, `AUDIT.VIEW`; tenant admin has `VIEW.OWN`, `USER.*`, `BRANDING.MANAGE`, `CONFIG.VIEW`, `AUDIT.VIEW`; branch admin has `VIEW.OWN`. `TENANT.CONFIGURATION.UPDATE` is kept for compatibility. |
| Tenant resolution (TEN-05, JP7-06) | Done | `SharedKernel/Tenancy` (`ITenantContextResolver`, `TenantResolution`, `TenantHeaders`), `Services/TenantContextResolver.cs`, `Domain/Rules/TenantScopeRules.cs`, host `Security/TenantResolutionMiddleware.cs`, `Security/HttpTenantContext.cs`. `PlatformTenantContext` is now only the default for the MCP host, design-time tools and tests. |
| Suspended tenant staff | Done | `ITenantStatusReader` (Tenant) used by Identity's `TenantSuspensionGuard` in `SessionIssuer` (sign-in), `RefreshTokenRotator` (refresh) and `SessionValidator` (every request for non-members): staff whose tenants are all suspended or closed are refused and their sessions end. |
| Events (outbox) | Done | `TenantOutboxMessages`, `TenantOutboxDispatcher`, `TenantOutboxSchedule`, `ITenantEventSubscriber`, `TenantEventTypes`. No subscribers yet. |
| API authorization | Done | All routes need sign-in (host fallback policy plus group policy); platform-only operations check permission and platform scope; tenant routes check `TenantScopeRules.Covers`. |
| MCP tools | Partial | Read-only `tenant_list`, `tenant_find`, `tenant_calculate_statistics`; no write tools while the MCP host has no authentication. |
| Metadata Portal (TEN-10) | Partial | `/tenants`: status tabs, counts, list, details with readiness, lifecycle actions with reason, retry provisioning, create form, invitations (send, resend, revoke), status history and audit. api-client `tenantsApi`, `tenantKeys`, tenant types. No edit-details form, users table or accept-invitation screen yet. |
| Tests (TEN-15) | Partial | `tests/Matrimony.Tenant.Tests` (56 tests: lifecycle, codes, details, readiness, provisioning, invitations, resolution and cross-tenant substitution) and `tests/Matrimony.Identity.Tests/TenantAccessRulesTests.cs`. No HTTP-level substitution tests across every tenant-aware route. |

## Acceptance criteria

| ID | Criterion | Status | Evidence or gap |
|----|-----------|--------|-----------------|
| TEN-001 | Tenant code unique and immutable | Done | `TenantCodeRules`, private setter, unique index, `tenant.code_taken`. |
| TEN-002 | Only platform authority creates a tenant | Done | `TENANT.CREATE` policy plus `TenantAccessGuard.EnsurePlatformAsync` (platform scope). |
| TEN-003 | Provisioning retry creates no duplicates | Done | Idempotency key replay, per-step progress, invitation reuse, `BranchProvisioner` find-before-create. |
| TEN-004 | Activation requires readiness checks | Done | `TenantReadiness`, `tenant.not_ready` with missing checks. |
| TEN-005 | Owner token stored hashed | Done | `InvitationTokens.Hash`, unique `TokenHash`. |
| TEN-006 | Unverified domain cannot route | Missing | No domains (TEN-07). |
| TEN-007 | TenantId substitution cannot cross tenant | Partial | `X-Tenant-Id` outside scope is refused; tenant routes check scope; global filters now use the resolved tenant. Bricks with no `TenantId` column still rely on their own scope checks. |
| TEN-008 | Cache, jobs, object storage tenant-scoped | Missing | Sockets carry no tenant; jobs run with platform scope. |
| TEN-009 | Suspension does not delete data | Done | Status change only; sign-in refused. |
| TEN-010 | Reactivation is authorized | Partial | `TENANT.REACTIVATE`, platform scope, reason. No billing/policy check (needs Subscription, TEN-12). |
| TEN-011 | Unsafe configuration key rejected | Missing | No tenant configuration (TEN-09). |
| TEN-012 | Tenant cannot weaken platform guardrails | Partial (elsewhere) | Field-setting guardrails in Profile, Preferences, Search. |
| TEN-013 | Published configuration versioned | Missing | TEN-09. |
| TEN-014 | Closure follows retention/export policy | Partial | Two-step closure with explicit confirmation; no export, retention or legal-hold workflow. |
| TEN-015 | Support access scoped and audited | Missing | TEN-13. |

## Gaps

### P0

| Area | Status | Gap | Story |
|------|--------|-----|-------|
| Cross-tenant HTTP tests | Missing | Integration tests that call every tenant-aware route with another tenant's id (needs a test host). | TEN-15, NFR-10-01 |
| Tenant columns in other bricks | Missing (other bricks) | Only `MemberTenant`, `BureauBranch`, `MatchmakerStaff`, `CrmLead` and Tenant's own records implement `ITenantScoped`; owning bricks must add `TenantId` where data is tenant-owned. | TEN-05 |

### P1

| Area | Status | Gap | Story |
|------|--------|-----|-------|
| Tenant configuration | Missing | `TenantConfiguration` with allowlist, typed values, draft/publish, versions, guardrails; `GET/PUT /{id}/configuration`, `POST .../publish`. | TEN-09 |
| Subscription integration | Missing | Subscription contract for the provisioning "subscription link" step and the billing check on reactivation. | TEN-12, TEN-010 |
| Audit and support access | Partial | Audit list exists; JIT support access (scoped, time-limited, justified) with `TENANT.SUPPORT.ACCESS` is missing. | TEN-13, TEN-015 |
| Tenant users management | Partial | Suspend/remove tenant users and sync with Identity role revocation; last-access tracking. | TEN-06 |
| Tenant-scoped sockets | Missing | Tenant prefix for cache and storage keys, tenant id in `BackgroundWork`. | TEN-05, TEN-008 |
| Admin UI | Partial | Metadata Portal edit-details form and users table; accept-invitation screen in the Public / Data Entry portal; development delivery of the invitation token (today it only goes through the notification socket). | TEN-10, TEN-03 |
| Event subscribers | Missing | Branch, Identity and Subscription do not subscribe to tenant events yet. | TEN-02, TEN-04 |
| Resolution cost | Open | Each staff request reads the staff scope and tenant status (3 small queries); add caching through `ICacheStore` if needed. | NFR |

### P2

| Area | Status | Gap | Story |
|------|--------|-----|-------|
| Domains | Missing | `TenantDomain`, verification socket, host-based resolution for verified domains only. | TEN-07, TEN-006 |
| Branding | Missing | `TenantBranding` with scanned assets through `IFileStorage`; Public Portal bureau branding. | TEN-08 |
| Closure workflow | Partial | Export, retention, deletion and legal hold before `Closed`; status screen. | TEN-14 |
| Tenant self-service UI | Missing | Data Entry Portal tenant settings for tenant admins (`GET /api/tenants/current` is ready). | TEN-10 |
| Separate database per tenant | Not planned | Enterprise option. | - |

## Behaviour other bricks must know

1. `ITenantContext.TenantId` is now real in the API host: staff requests are filtered to their tenant by the global query filter; staff without a tenant see no tenant-scoped rows (`Guid.Empty`); members, anonymous callers, platform staff and background jobs keep `null` (all tenants).
2. Staff may pick one of their tenants with the `X-Tenant-Id` header; any other value returns 403 `tenant.forbidden`.
3. Staff of a suspended or closed tenant cannot sign in (`identity.tenant_suspended`) and their sessions end on the next request.
4. `IBranchProvisioner`, `ITenantAccessGranter`, `ITenantStatusReader`, `ITenantContextResolver` and `ITenantEventSubscriber` live in `SharedKernel/Tenancy`.
