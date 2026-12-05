# Tenant brick: gaps

This file compares "10. Tenant" ([docs/specs/10-tenant.md](../specs/10-tenant.md), read with [00-platform-baseline.md](../specs/00-platform-baseline.md)) and the brick's `REQUIREMENTS.md` with the code in `src/Bricks/10.Tenant`, the tenant plumbing in SharedKernel and DataLayer, the api-client and the Metadata Portal. The spec's stories are TEN-01 to TEN-15 (acceptance criteria TEN-001 to TEN-015). Only the scaffold exists today: one read-only entity with three anonymous read endpoints. Rough coverage: about 5 %.

Last reviewed: 2026-12-05.

## Decisions taken

These are the places where the project's rules (CLAUDE.md) replace the spec. None of them is implemented yet; they are the rules the implementation must follow.

| # | Decision | What the code does or must do |
|---|----------|-------------------------------|
| 1 | Routes | The spec uses `/api/v1/tenants`. The project has no versioned routes: everything goes under `/api/tenants` (already the group in `TenantEndpoints`). |
| 2 | Database | The spec recommends PostgreSQL. The project uses SQL Server with one schema per brick (`tenant`, `TenantDbContext`). Shared database with `TenantId` columns stays the MVP model (BR-10-04). |
| 3 | Error codes | Codes follow `tenant.<reason>` through `BusinessRuleException` (`tenant.code_taken`, `tenant.invalid_transition`, `tenant.not_ready`, ...) instead of the spec's names. |
| 4 | Frontend | The spec says React web. Screens go in the Expo Metadata Portal (platform) and Data Entry Portal (tenant self-service). |
| 5 | Vendors | Domain verification (DNS), branding asset scanning and invitation e-mail must go through integration sockets (`IFileStorage`, `INotificationDispatcher`, a new DNS-verification socket), never a vendor SDK. |
| 6 | Entity name | The aggregate is `BureauTenant` (CLAUDE.md: an entity name must not equal the brick name). The spec's `Tenant` maps to it. |
| 7 | Tenant roles and users | Role definitions, role assignments and `UserTenantAccess` already live in Identity. The spec's `TenantUser` must not duplicate them: Tenant owns the membership/invitation lifecycle and calls Identity through a SharedKernel contract for the role assignment (`RoleAssignmentReference`). To be confirmed when TEN-06 starts. |
| 8 | Two requirement sources disagree | `REQUIREMENTS.md` (Draft v2) has tenant types Platform/Bureau/Franchise/Partner and states Draft → PendingApproval → Active → Suspended → Closed; the baseline spec has BUREAU/FRANCHISE/AGENCY/ENTERPRISE/INTERNAL and PROVISIONING → ACTIVE → SUSPENDED → CLOSURE_PENDING → CLOSED. The code has neither (Pending/Active/Archived). The baseline spec should win; `jira/plan/brickRequirements.json` needs updating to match. |

## What exists today

| Area | Status | Evidence |
|------|--------|----------|
| Schema and DbContext | Partial | `Matrimony.Tenant.Infrastructure/Persistence/TenantDbContext.cs` (schema `tenant`, one `DbSet`), migrations `20261130185559_InitialCreate` and `20261130202029_JourneyPhases1And2`. |
| Tenant entity | Partial | `Matrimony.Tenant.Domain/Entities/BureauTenant.cs`: `Name`, `Code` (16), `City`, `Status` (`Pending`, `Active`, `Archived` in `Enums/BureauTenantStatus.cs`, stored as string). `Activate()` and `Archive()` exist but nothing calls them. No legal name, type, country, currency, time zone, culture, contact, registration reference, lifecycle timestamps or row version. |
| Seed | Done | `Persistence/Seeds/BureauTenantSeed.cs`: Sri Lakshmi Marriage Bureau (`SLMB`), Active. |
| Read API | Partial | `Matrimony.Tenant.Api/Endpoints/TenantEndpoints.cs`: `GET /api/tenants` (active only), `GET /api/tenants/{id}`, `GET /api/tenants/statistics`. All three are anonymous (no `RequireAuthorization`), and endpoints are lambdas rather than `ToOkAsync` one-expressions. |
| Service | Partial | `BusinessLogicServices/Services/BureauTenantService.cs`: find, list active (filters in memory after loading every row), statistics. No create or lifecycle operations. |
| Tenant directory contract | Done (basic) | `SharedKernel/Directory/ITenantDirectory.cs` (`IsActiveTenantAsync`), implemented by `BusinessLogicServices/Services/TenantDirectory.cs`, used by Member's `Helpers/TenantScopeGuard.cs`. |
| MCP tools | Partial | `Matrimony.Tenant.Mcp/Tools/TenantTools.cs`: `tenant_list`, `tenant_find`, `tenant_calculate_statistics` (read-only). The MCP host has no authentication. |
| Tenant context | Placeholder | `SharedKernel/ITenantContext.cs` (`Guid? TenantId`); the only implementation is `DataLayer/PlatformTenantContext.cs`, which always returns `null`, registered by `DataLayerRegistration.AddDataLayerDefaults`. No host overrides it. |
| Query filter | Partial | `DataLayer/Conventions/QueryFilterFactory.cs` adds `CurrentTenantId == null OR entity.TenantId == CurrentTenantId` for `ITenantScoped` entities. Because the context is always `null`, the filter never restricts anything. |
| Tenant stamping on insert | Partial | `DataLayer/Auditing/EntityEntryAuditing.AssignTenant` fills `TenantId` only when empty and a tenant is known, which is never today. |
| Tenant-scoped entities | Partial | Only four entities implement `ITenantScoped`: `MemberTenant` (Member), `BureauBranch` (Branch), `MatchmakerStaff` (Matchmaker), `CrmLead` (Crm). Profiles, preferences, interests, shortlists, chat, subscriptions and so on carry no `TenantId`. |
| Staff scope (Identity) | Done (outside brick) | `Identity.Domain/Entities/UserTenantAccess.cs`, `Identity.BusinessLogicServices/Services/StaffScopeReader.cs` (`IStaffScopeReader`), used by Member/Profile/Preferences/Search guards. This is the only working tenant-isolation mechanism. |
| Permissions | Partial | Only `TENANT.CONFIGURATION.UPDATE` exists (`Identity.Domain/Catalogue/PermissionCatalogue.cs`), granted to the Tenant administrator role and used by no endpoint. |
| api-client | Partial | `packages/api-client/src/types/Tenant.ts` (`id`, `name`, `code`, `city`, `status`), `bureauApi.listTenants`, `usersApi.listTenants` (returns `unknown[]`), `'tenants'` in `BrickRoute`. |
| Metadata Portal | Partial | `apps/metadata-portal/src/app/tenants.tsx` shows three `BrickStatisticsCard`s (tenants, branches, admin counts). No list, detail, create, approve or suspend. Tenant pickers in `components/users/AccessTab.tsx` and the field-settings panels read the tenant list. |
| Tests | Missing | No `tests/Matrimony.Tenant.Tests` project. |
| Docs | Stale | `src/Bricks/10.Tenant/README.md` lists `POST /api/tenants` (`CreateAsync`) and the `tenant_create` tool; neither exists. |

## Coverage by spec section

| Spec section | Status | Notes |
|--------------|--------|-------|
| 10.2 Tenancy model | Partial | Shared database plus `TenantId` columns on four entities; tenant is never resolved from claims, host or selection. |
| 10.3 Entities | Partial (1 of 9) | `BureauTenant` only, with 3 of ~19 fields. Missing `TenantUser`, `TenantDomain`, `TenantInvitation`, `TenantBranding`, `TenantConfiguration`, `TenantProvisioningJob`, `TenantStatusHistory`, `TenantAudit`. |
| 10.4 Lifecycle and provisioning | Missing | No state machine, transitions, provisioning steps, readiness checks, idempotency or events. |
| 10.5 Isolation | Partial | Query-filter plumbing exists but is inert; service-level staff-scope checks exist in some bricks (Identity scope). No tenant-scoped cache keys, storage keys or jobs; no support access; no cross-tenant tests. |
| 10.5 Configuration | Missing (in this brick) | Profile, Preferences and Search have their own Platform → Tenant → Branch field-setting overrides with guardrails; there is no generic `TenantConfiguration` with allowlist, versions or publish. |
| 10.6 APIs | Partial (2 of 22) | `GET /` and `GET /{id}` exist, unauthenticated. All write, lifecycle, users, invitations, domains, configuration, provisioning and audit routes are missing. |
| 10.7 Frontend | Missing | Only a statistics card. None of the eleven screens exist. |
| 10.7 Permissions | Missing | 0 of 18 `TENANT.*` permissions; `TENANT.CONFIGURATION.UPDATE` exists under a non-spec name. |
| Events | Missing | No outbox; none of `TenantCreated`, `TenantActivated`, `TenantSuspended`, `TenantClosed`. |

## Acceptance criteria

| ID | Criterion | Status | Evidence or gap |
|----|-----------|--------|-----------------|
| TEN-001 | Tenant code unique and immutable | Partial | `Code` has a private setter, but there is no unique index (snapshot only indexes `Status`) and no create path that validates it. |
| TEN-002 | Only platform authority creates a tenant | Missing | No create endpoint; existing endpoints are anonymous. |
| TEN-003 | Provisioning retry creates no duplicates | Missing | No provisioning. |
| TEN-004 | Activation requires readiness checks | Missing | `Activate()` sets the status unconditionally and is unused. |
| TEN-005 | Owner invitation token stored hashed | Missing | No invitations. |
| TEN-006 | Unverified domain cannot route | Missing | No domains, no host-based resolution. |
| TEN-007 | TenantId substitution cannot cross tenant | Partial | Member/Profile/Preferences/Search check the caller's `StaffScope`; the global filter is inert and most bricks have no `TenantId`. Tenant endpoints themselves accept any id from anyone. |
| TEN-008 | Cache, jobs and object storage tenant-scoped | Missing | `ICacheStore`, `IFileStorage` and `IBackgroundJobScheduler` take plain keys and carry no tenant. |
| TEN-009 | Suspension does not delete data | Missing | No suspend operation. |
| TEN-010 | Reactivation is authorized | Missing | No reactivate operation. |
| TEN-011 | Unsafe configuration key rejected | Missing | No tenant configuration. |
| TEN-012 | Tenant cannot weaken platform guardrails | Partial (elsewhere) | Guardrails exist for field settings in Profile, Preferences and Search; nothing generic in Tenant. |
| TEN-013 | Published configuration versioned | Missing | No tenant configuration versions. |
| TEN-014 | Closure follows retention/export policy | Missing | No closure. |
| TEN-015 | Support access scoped and audited | Missing | No JIT support access; `UserTenantAccess` grants can expire but are not justified or audited as support access. |

## Gaps

### P0: foundation and isolation

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|--------------------|
| Unauthenticated tenant API | Missing | `GET /api/tenants`, `/{id}` and `/statistics` have no authorization, and MCP tools are open. Add `TENANT.VIEW.PLATFORM` / `TENANT.VIEW.OWN` checks; own-tenant reads resolve the tenant from the caller's scope. Note: tenant pickers in the Metadata Portal and public bureau lists call `GET /api/tenants` and need an authorised or public-summary route. | TEN-05, TEN-007 |
| Tenant context resolution | Missing | `PlatformTenantContext` returns `null` for every request, so the global filter and `AssignTenant` never apply. Add an HTTP tenant context in the API host (from `IStaffScopeReader` default tenant or an authorised `X-Tenant` selection validated against `UserTenantAccess`; later verified domain), platform roles keep `null` only where explicitly allowed. Requires a SharedKernel contract and an additive change in the host's `Composition/`. | TEN-05, TEN-007 |
| Data model | Missing | Extend `BureauTenant` (legal/display name, `TenantType`, spec status set, country, currency, time zone, culture, primary contact, registration reference, activated/suspended/closed timestamps, row version), unique index on `Code`, backfill the seeded row. Add `TenantStatusHistory` and `TenantAudit`. | TEN-01, TEN-001 |
| Lifecycle | Missing | State machine in `Domain/Rules` (Provisioning → Active ↔ Suspended → ClosurePending → Closed), endpoints `activate`, `suspend`, `reactivate`, `close`, `PUT /{id}`, history with actor and reason, `tenant.*` errors. Suspended tenant staff must be refused at sign-in (`REQUIREMENTS.md` acceptance) through an Identity check against `ITenantDirectory`. | TEN-04, TEN-009, TEN-010 |
| Create and provisioning | Missing | `POST /api/tenants` (platform only), `TenantProvisioningJob` with idempotency key and resumable steps (owner invitation, roles, configuration template, default branch, subscription link, readiness, activate). | TEN-02, TEN-002, TEN-003, TEN-004 |
| Permissions | Missing | Add the 18 `TENANT.*` permissions to Identity's catalogue (Identity brick change, additive) and map `TENANT.CONFIGURATION.UPDATE` to `TENANT.CONFIG.MANAGE`. | TEN-05, TEN-06 |
| Events and outbox | Missing | `TenantOutboxMessages` saved with the state change; `TenantCreated`, `TenantActivated`, `TenantSuspended`, `TenantClosed`; `ITenantEventSubscriber` in SharedKernel so Branch, Identity and Subscription can react. | TEN-02, TEN-04 |
| Cross-tenant tests | Missing | `tests/Matrimony.Tenant.Tests` for lifecycle rules, plus tests that substitute another tenant's id on every tenant-aware route. | TEN-15, TEN-007, NFR-10-01 |

### P1: users, invitations, configuration, integration

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|--------------------|
| Owner invitation | Missing | `TenantInvitation` with hashed token, expiry, resend, revoke and accept; delivery through `INotificationDispatcher`. | TEN-03, TEN-005 |
| Tenant users | Missing | `TenantUser` (Invited/Active/Suspended/Removed, one active row per tenant and user), `GET /{id}/users`; role assignment delegated to Identity through a contract (decision 7). | TEN-06 |
| Tenant configuration | Missing | `TenantConfiguration` with a schema allowlist, typed values, draft/publish, immutable versions, effective dates and guardrails against platform minimums; `GET /{id}/configuration`, `PUT .../{key}`, `POST .../publish`. Decide how this relates to the per-brick field settings and Admin's `ConfigurationDocument`. | TEN-09, TEN-011, TEN-012, TEN-013 |
| Branch integration | Missing | Default branch during provisioning needs a create contract implemented by Branch (Branch has read endpoints only and `IBranchDirectory` is read-only). | TEN-11 |
| Subscription integration | Missing | Tenant/customer subscription link during provisioning and on reactivation (billing check) needs a Subscription contract. | TEN-12, TEN-010 |
| Audit and support access | Missing | `GET /{id}/audit`; JIT support access (scoped, time-limited, justified, audited) with `TENANT.SUPPORT.ACCESS`. | TEN-13, TEN-015 |
| Admin UI (platform) | Missing | Metadata Portal: tenant list, create, detail (overview, legal details, status actions), users and invitations, audit. api-client `tenantsApi`, `tenantKeys`, full `Tenant` type. | TEN-10 |
| Tenant-scoped sockets | Missing | Tenant prefix for cache keys and storage keys, tenant id carried in `BackgroundWork`; additive changes to `Matrimony.Integrations.Abstractions`. | TEN-05, TEN-008 |

### P2: domains, branding, closure

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|--------------------|
| Domains | Missing | `TenantDomain` (custom/subdomain, verification method and status, primary), `GET/POST /{id}/domains`, `POST .../verify` through a DNS-verification socket; host-based tenant resolution only for verified domains. | TEN-07, TEN-006 |
| Branding | Missing | `TenantBranding` (display name, logo and favicon keys via `IFileStorage` with signature/scan checks, approved colour tokens, tagline, public contact, theme version); Public Portal bureau branding on assisted pages (US-10-02). | TEN-08 |
| Closure | Missing | Closure workflow with export, retention, deletion and legal hold before `Closed`; closure/export status screen. | TEN-14, TEN-014 |
| Tenant self-service UI | Missing | Data Entry Portal tenant settings (branding, domains, users, effective configuration, subscription summary) for tenant admins. | TEN-10 |
| Separate database per tenant | Not planned | Enterprise isolation option (BR-10-04, spec 10.2); out of MVP. | - |
| Requirements sync | Stale | `jira/plan/brickRequirements.json` (and so `REQUIREMENTS.md`) and `README.md` disagree with the baseline spec and the code (decision 8, README routes). | - |

## Risky points in the current code

1. Tenant endpoints and MCP tools are open to anonymous callers: anyone can list tenants, read any tenant by id and read statistics.
2. The global tenant filter looks like protection but never filters (`PlatformTenantContext.TenantId` is always `null`, and `null` means "all tenants"). Isolation today depends entirely on service-level `StaffScope` checks in Member, Profile, Preferences and Search; bricks without such checks (Branch, Matchmaker, Crm lists) return every tenant's rows.
3. Once a real tenant context is plugged in, a `null` tenant will still mean "see everything". The resolver must make platform-wide access explicit, or a missing tenant on a staff request silently widens access.
4. `TenantDirectory.IsActiveTenantAsync` is the only lifecycle signal other bricks read; nothing changes a status, so a tenant can never be suspended and staff of a suspended tenant can still sign in.
5. `Code` has no unique index, so TEN-001 is not enforced at the database.

## Suggested implementation order

1. TEN-01: extend `BureauTenant`, unique code, status history, audit, outbox; migration with backfill of the seeded tenant; unit tests for rules.
2. TEN-05 (part 1): secure the existing endpoints and tools with `TENANT.*` permissions (Identity catalogue, additive) and own-tenant resolution from `IStaffScopeReader`.
3. TEN-04: lifecycle endpoints and rules, `TenantSuspended`/`TenantActivated` events, sign-in refusal for suspended tenants (Identity consumes `ITenantDirectory`).
4. TEN-02, TEN-03: platform create, provisioning job with idempotent steps, owner invitation with hashed token.
5. TEN-11, TEN-12: Branch and Subscription contracts for default branch and subscription link; readiness checks gate activation (TEN-004).
6. TEN-10: Metadata Portal tenant list, create, detail and status actions; api-client `tenantsApi`.
7. TEN-05 (part 2), TEN-15: HTTP tenant context in the API host, tenant-scoped sockets, cross-tenant substitution tests.
8. TEN-06, TEN-09, TEN-13: tenant users, versioned configuration with guardrails, audit and JIT support access.
9. TEN-07, TEN-08, TEN-14: domains, branding, closure.
