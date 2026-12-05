# Admin brick: gaps

This file compares "19. Admin" ([docs/specs/19-admin.md](../specs/19-admin.md), stories ADM-01 to ADM-15, acceptance ADM-001 to ADM-020) and the brick's [REQUIREMENTS.md](../../src/Bricks/19.Admin/REQUIREMENTS.md) (US-19-01..03, FR-19-01..05, BR-19-01..03) with the code in `src/Bricks/19.Admin`, the Identity brick's access control, `@matrimony/api-client` and the Metadata and Data Entry portals.

Last reviewed: 2026-12-05.

Overall: about 25% of the spec is covered, counting the role and permission work already done in Identity. The Admin brick itself has three working features (configuration documents, field change history with revert, back-office cases) and a scaffold `AuditEntry` with no fields. Approvals, feature flags, reference data, support access, admin audit, system health and the tenant and branch consoles are missing.

## Decisions taken

| # | Decision | What the code does |
|---|----------|--------------------|
| 1 | Routes | The spec uses `/api/v1/admin`. The project has no versioned routes, so endpoints live under `/api/admin/...`. |
| 2 | Roles and permissions live in Identity | The spec puts Role, Permission, RolePermission and UserRoleAssignment in Admin. The project keeps them in Identity (`AccessRole`, `AccessPermission`, `RolePermission`, `UserRoleAssignment`, `UserPermissionOverride`, `UserTenantAccess`, seeded from `Identity.Domain/Catalogue`), exposed under `/api/identity/roles`, `/api/identity/permissions` and `/api/identity/users/{id}/roles`. Admin should not duplicate them; the Metadata Portal's Roles and Permissions screens call Identity. |
| 3 | Allow/deny overrides | The spec prefers a purely additive model. Identity has `UserPermissionOverride` with Allow and Deny (deny wins), with a mandatory reason and optional expiry. Kept; precedence is unambiguous (deny wins). |
| 4 | Database and stack | SQL Server schema `admin`, .NET 10, Expo portals instead of PostgreSQL, .NET 8 and React web. |
| 5 | Error codes | `BusinessRuleException` codes, but the brick currently uses `configuration.*`, `back_office.*` and `history.*` prefixes, not `admin.<reason>`. New work should use `admin.<reason>`; renaming the existing codes is a breaking change for the portals and needs a decision. |
| 6 | Configuration documents | Instead of per-module typed `ConfigurationPublication`, the brick stores free JSON documents per `(area, key)`. Several bricks (Profile, Preferences, Search, Interest, Shortlist) own their own field settings and publication instead of using Admin. |

## What exists today

| Feature | Status | Evidence |
|---------|--------|----------|
| Configuration documents: draft, publish, discard | Partial | `Admin.Domain/Entities/ConfigurationDocument.cs`, `Domain/Rules/ConfigurationRules.cs` (areas `portal-ui`, `permissions`, `preference-profiles`, `preference-allocations`; JSON well-formedness and 64 KB limit only), `BusinessLogicServices/Services/ConfigurationService.cs`, `Api/Endpoints/ConfigurationEndpoints.cs` (`/api/admin/configuration`, PlatformAdmin role policy), api-client `apis/configurationApi.ts`, Metadata Portal `hooks/useConfigurationEditor.ts`, `useConfigurationActions.ts`, `usePublishAll.ts`, screens `portal-ui.tsx`, `preferences.tsx`. |
| Published portal UI read | Done | `GET /api/admin/portal-ui/{portal}` (anonymous), `packages/api-client/src/hooks/usePortalUi.ts`, used by every portal's `PortalShell`. |
| Field change history and revert | Partial | `Domain/Entities/FieldChangeRecord.cs`, `Services/FieldChangeHistoryRecorder.cs` (fed by `DataLayer/History/FieldChangeInterceptor.cs`), `Services/FieldChangeHistoryService.cs`, `Api/Endpoints/FieldChangeHistoryEndpoints.cs`, `DataLayer/History/FieldChangeReverter.cs`, MCP `Tools/FieldChangeHistoryTools.cs` (`admin_list_history`), api-client `apis/historyApi.ts`, Data Entry Portal History screen and `useRevertChange.ts`. Tests: `tests/Matrimony.History.Tests` (2 record tests, 4 value round-trip tests). |
| Back-office cases | Partial | `Domain/Entities/BackOfficeCase.cs` (Refund, DataExport, AccountDeletion, DuplicateMerge, PaymentCorrection, Report; Pending, Approved, Rejected, Flagged), `Domain/Rules/BackOfficeCaseRules.cs`, `Services/BackOfficeService.cs`, `Api/Endpoints/BackOfficeEndpoints.cs`, api-client `apis/backOfficeApi.ts`, Metadata Portal `back-office.tsx`. |
| Audit entry | Missing (scaffold) | `Domain/Entities/AuditEntry.cs` has only a `Status`; `AdminEndpoints.cs` exposes list, find, create and statistics with no authorization; MCP `admin_list`, `admin_find`, `admin_create`, `admin_calculate_statistics`. |
| Roles, permissions, assignments | Done in Identity | `Identity.Domain/Entities/AccessRole.cs`, `AccessPermission.cs`, `UserRoleAssignment.cs`, `UserPermissionOverride.cs`, `UserTenantAccess.cs`, `Identity.Api/Endpoints/RoleEndpoints.cs`, `UserAccessEndpoints.cs`, `UserAdministrationEndpoints.cs`, `BusinessLogicServices/Helpers/AssignmentGuard.cs`, `EffectiveAccessResolver.cs`; Metadata Portal `roles.tsx`, `permissions.tsx`, `users.tsx`. |
| Master data screen | Partial (read-only) | Metadata Portal `master-data.tsx` shows static lists from `@matrimony/ui` `profileOptions` (`constants/masterDataCategories.ts`); no server data. |

## Coverage by spec section

### 19.2 Admin scopes

| Scope | Status | Notes |
|-------|--------|-------|
| Platform Admin | Partial | Configuration, back office and history work, but behind the `PlatformAdmin` role policy, not `ADMIN.*` permissions. No flags, reference data, support access, audit or health. Tenant lifecycle belongs to brick 10. |
| Tenant Admin | Missing | No tenant-scoped admin endpoint or console. `TENANT_ADMIN` holds `ADMIN.BACKOFFICE.DECIDE` (`RoleCatalogue.cs`), yet back office requires the PlatformAdmin role, so the permission has no effect. |
| Branch Admin | Missing | No branch console. Branch admins can revert history (`MEMBER.HISTORY.REVERT`) for any member, with no branch check. |

### 19.3 Entities

| Entity | Status | Where / gap |
|--------|--------|-------------|
| Role | Done in Identity | `AccessRole` (Code, Name, Description, ScopeType, IsSystemRole, IsActive). No `Version`. |
| Permission | Done in Identity | `AccessPermission` (Code, ModuleCode, Resource, Action, Description, IsHighPrivilege). `RiskLevel` is a boolean, no `IsAssignable`. |
| RolePermission | Done in Identity | `RolePermission`. |
| UserRoleAssignment | Partial in Identity | `UserRoleAssignment` (scope, tenant, branch, assigned by/at, expiry, active). No `ReasonCode`, `Status` is a boolean. |
| AdminActionRequest | Partial | `BackOfficeCase` is a simplified request: no `TargetReference`, `RiskLevel`, `ApprovalPolicyVersion`, Executing/Completed/Failed/Cancelled states or execution. `Amount` is `decimal`, not minor units plus currency (baseline rule 11). |
| FeatureFlag | Missing | None. |
| ReferenceDataSet / Item | Missing | None (static lists in the UI). |
| ConfigurationPublication | Partial | `ConfigurationDocument` keeps one draft and only the latest published content; earlier versions are overwritten, so published versions are not immutable. No ModuleCode, ScopeType/ScopeId, Validated/Scheduled/RolledBack status, ChangeSummary, ApprovedBy or EffectiveAtUtc. |
| SupportAccessGrant | Missing | None. |
| AdminAudit | Partial | `FieldChangeRecord` covers field changes of `IChangeTracked` entities (profile, member account). Admin actions themselves (publish, decide, role changes) are not audited in Admin; no reason, IP, user agent or correlation id; not tenant-scoped. `AuditEntry` is an empty scaffold. |

### 19.4 Authorization model

| Step | Status | Notes |
|------|--------|-------|
| Authenticate, resolve role, check permission | Partial | Identity's `IPermissionReader` and `AuthorizationPolicies.Permission(...)` exist, but Admin endpoints use role policies (`PlatformAdmin`, `Staff`) except revert. `/api/admin`, `/api/admin/{id}`, `POST /api/admin`, `/api/admin/statistics` have no authorization at all. |
| Resolve scope (tenant, branch) | Missing | Waits for tenant resolution (JP7-06); history list and revert don't check the member's branch or tenant (`IStaffScopeReader` exists but isn't used). |
| Ownership, delegation, field policy, data classification | Missing | Not applied to history (old and new values of any field are returned to any staff user). |
| Audit sensitive access | Missing | |
| Time-bound support grant | Missing | |

### 19.5 Approval and configuration

| Rule | Status | Notes |
|------|--------|-------|
| Maker-checker for high-risk actions | Missing | `BackOfficeCase.Decide` lets the requester approve their own case. |
| Approval records reason and policy version | Partial | Reason required on reject/flag only; no policy version. |
| Execution idempotent, recoverable, retryable | Missing | Decisions are recorded only; nothing is executed by the owning brick. |
| Break-glass with expiry and post-use review | Missing | |
| Typed, schema-validated values | Partial | Only "is valid JSON" and size; no schema per area, no cross-property validation. |
| Platform -> Tenant -> Branch inheritance | Missing | Documents are global (individual bricks implement their own hierarchies). |
| Immutable published versions | Missing | `Publish` overwrites `PublishedContent`. |
| Preview / effective config | Missing | |
| Future scheduling | Missing | |
| Rollback by new version | Missing | No version history to roll back to. |
| No arbitrary SQL/scripts | Done | Content is data only. |
| Flags never act as permission | Missing | No flags yet. |

### 19.6 APIs

| Spec endpoint | Status | Project route |
|---------------|--------|---------------|
| GET /users | Done in Identity | `GET /api/identity/users` |
| GET/POST /roles, PUT /roles/{id} | Done in Identity | `/api/identity/roles` |
| GET /permissions | Done in Identity | `/api/identity/permissions` |
| POST/DELETE /role-assignments | Done in Identity | `POST/DELETE /api/identity/users/{userId}/roles` |
| /action-requests (+ approve, reject, execute) | Partial | `/api/admin/back-office` (list, open, `/{id}/{decision}`); no execute |
| /feature-flags (+ publish) | Missing | |
| /reference-data/{dataset} | Missing | |
| GET /configurations, /validate, /publish | Partial | `/api/admin/configuration/{area}/{key}` with save draft, publish, discard; no validate |
| /support-access-requests (+ approve, revoke) | Missing | |
| GET /audit | Partial | `GET /api/admin/history` (field changes only) |
| GET /system-health | Missing | |

### 19.7 Frontend

| Console | Status | Notes |
|---------|--------|-------|
| Platform: overview, roles, configuration | Partial | Metadata Portal `index.tsx` (Overview), `roles.tsx`, `permissions.tsx`, `users.tsx`, `portal-ui.tsx`, `preferences.tsx`, `tenants.tsx`. |
| Platform: flags, reference data, audit, job queues, health, support access | Missing | `master-data.tsx` is read-only; no audit screen (`docs/gaps/metadata-portal.md` row "Audit log"). |
| Platform: moderation and financial approval links | Partial | `back-office.tsx` (decide cases, no execution). |
| Tenant console | Missing | |
| Branch console | Missing | Data Entry Portal History screen covers revert only; the UI gates revert on `role === 'BranchAdmin' \|\| 'PlatformAdmin'` (`apps/data-entry-portal/src/helpers/isSupervisor.ts`), while the API checks `MEMBER.HISTORY.REVERT`. |

### 19.7 Permissions

| Permission | Status |
|------------|--------|
| ADMIN.DASHBOARD.VIEW, ADMIN.CONFIG.VIEW, ADMIN.CONFIG.PUBLISH, ADMIN.ACTION.REQUEST, ADMIN.ACTION.APPROVE, ADMIN.FEATURE_FLAG.MANAGE, ADMIN.REFERENCE_DATA.MANAGE, ADMIN.SUPPORT_ACCESS.REQUEST/APPROVE/REVOKE, ADMIN.AUDIT.VIEW, ADMIN.SYSTEM_HEALTH.VIEW, ADMIN.BULK_OPERATION.APPROVE | Missing from the catalogue |
| ADMIN.CONFIG.MANAGE | Partial: exists as `ADMIN.CONFIGURATION.MANAGE` (`Identity.Domain/Catalogue/PermissionCatalogue.cs`) but no endpoint checks it |
| ADMIN.ACTION.APPROVE | Partial: exists as `ADMIN.BACKOFFICE.DECIDE` but no endpoint checks it |
| ADMIN.USER.VIEW, ADMIN.ROLE.MANAGE, ADMIN.PERMISSION.VIEW, ADMIN.ROLE.ASSIGN | Done in Identity as `IDENTITY.*` codes (`PermissionCodes.RoleView`, `RoleCreate`, `RoleUpdate`, `PermissionView`, `RoleAssign`) |

### Acceptance criteria

| ID | Status | Evidence / gap |
|----|--------|----------------|
| ADM-001 cannot assign permission not held/delegable | Missing | `AssignmentGuard` blocks self-grant and platform scope only; a tenant admin can assign any tenant role or override any permission. |
| ADM-002 tenant admin cannot assign platform role | Done in Identity | `AssignmentGuard.EnsureCanChangeAccessAsync` (`identity.scope_denied`). |
| ADM-003 branch admin cannot cross branch by URL | Missing | Identity does not check the actor's tenant/branch against the assignment target; Admin history and revert take any member id. |
| ADM-004 role scope and expiry enforced | Partial in Identity | `UserRoleAssignment.IsEffective` honours expiry; scope enforcement waits for JP7-06. |
| ADM-005 high-risk action requires approval | Missing | Back-office cases are optional records; refunds, exports and deletions run without them. |
| ADM-006 maker-checker separation | Missing | `BackOfficeCase.Decide` has no requester check. |
| ADM-007 support access expires | Missing | |
| ADM-008 support access audited per resource | Missing | |
| ADM-009 flag cannot bypass authorization | Missing | |
| ADM-010 config validated before publish | Partial | JSON syntax only (`ConfigurationRules.RequireContent`). |
| ADM-011 published config immutable | Missing | `ConfigurationDocument.Publish` overwrites. |
| ADM-012 rollback publishes new version | Missing | |
| ADM-013 tenant cannot weaken guardrails | Missing in Admin | Profile, Preferences and Search have their own guardrails; Admin documents have no scopes. |
| ADM-014 reference codes stable | Missing | |
| ADM-015 owning module executes business action | Contradicted | `FieldChangeReverter` writes the old value straight into the owning brick's DbContext, bypassing its domain rules, versioning, validation and outbox. Back-office decisions execute nothing. |
| ADM-016 bulk action previewed and permissioned | Missing | |
| ADM-017 audit protected from ordinary modification | Partial | `FieldChangeRecord` has private setters and no update endpoint, but it derives from `AuditableEntity` (soft-deletable) and revert mutates its status. |
| ADM-018 cross-tenant data not exposed | Missing | `FieldChangeRecord` and `ConfigurationDocument` are not `ITenantScoped`; history is readable by any staff user. |
| ADM-019 break-glass reviewed | Missing | |
| ADM-020 secrets never exposed | Partial | No secrets stored by Admin; history captures every changed field value (up to 4000 chars) with no classification filter, so sensitive fields could appear. |

### Stories

| Story | Status |
|-------|--------|
| ADM-01 roles/permissions | Done in Identity (ADMIN.* codes missing) |
| ADM-02 scoped assignments | Partial in Identity (scope not enforced against the actor) |
| ADM-03 RBAC/ABAC | Partial (permissions yes; scope, ownership, classification no; Admin uses role policies) |
| ADM-04 approval workflow | Partial (back-office cases without maker-checker or execution) |
| ADM-05 config control plane | Partial (global JSON documents) |
| ADM-06 validation/publication | Partial (publish only; no schema validation, history, scheduling, rollback) |
| ADM-07 feature flags | Missing |
| ADM-08 reference data | Missing (read-only static UI) |
| ADM-09 support access | Missing |
| ADM-10 platform UI | Partial |
| ADM-11 tenant UI | Missing |
| ADM-12 branch UI | Missing (history revert only) |
| ADM-13 audit | Partial (field change history only) |
| ADM-14 health/jobs | Missing |
| ADM-15 security tests | Missing (no `tests/Matrimony.Admin.Tests`; only `tests/Matrimony.History.Tests`) |

REQUIREMENTS.md mapping: US-19-01 / FR-19-03 master data Missing; US-19-02 / FR-19-02 flags Missing, configuration Partial; US-19-03 / FR-19-05 audit log Partial (no search or export); FR-19-01 Done in Identity; FR-19-04 verification queue lives in the Data Entry Portal (Profile brick); BR-19-01 "never check role names" is broken by the Admin endpoints' role policies and the Data Entry `isSupervisor` helper; BR-19-02 not enforced; BR-19-03 append-only Partial.

## Gaps by priority

### P0

| Gap | IDs |
|-----|-----|
| Lock down the scaffold: `/api/admin` list/find/create/statistics are anonymous; remove the `AuditEntry` scaffold or replace it with a real `AdminAuditEntry`. | ADM-013, ADM-017, ADM-018 |
| Add the `ADMIN.*` permissions to the Identity catalogue (additive) and switch every Admin endpoint from role policies to `AuthorizationPolicies.Permission(...)`; align the Data Entry revert button with the permission. | ADM-01, ADM-03, BR-19-01 |
| Scope history and revert: check the subject member against the caller's scope through `IStaffScopeReader`; make `FieldChangeRecord` tenant-aware. | ADM-003, ADM-018 |
| Revert through the owning brick: replace the direct DbContext write with a SharedKernel contract (e.g. `IFieldChangeRevertHandler` per source) implemented by Profile and Member so their rules, versions and outbox apply. | ADM-015 |
| Maker-checker on back-office cases: requester cannot decide their own case; record policy version; money as minor units plus currency (migration with backfill). | ADM-005, ADM-006, ADM-04 |
| Immutable configuration versions: a `ConfigurationVersion` row per publish, rollback = publish a copy as a new version, per-area schema validation before publish, `ConfigurationPublished` outbox event. | ADM-010, ADM-011, ADM-012, ADM-05, ADM-06 |
| Admin audit trail: append-only `AdminAuditEntry` (actor, scope, action, target, safe diff, reason, correlation id) written in the same save as every admin action; `GET /api/admin/audit` with filters. | ADM-13, ADM-017, US-19-03 |
| Delegation limit in Identity: an actor can only assign roles and permissions they hold, inside their own tenant/branch (Identity brick work, contract only from Admin). | ADM-001, ADM-003, ADM-004 |

### P1

| Gap | IDs |
|-----|-----|
| Feature flags: `FeatureFlag` with targeting rules, effective window, kill switch, publish, `FeatureFlagChanged`; SharedKernel `IFeatureFlagReader`; flags never consulted for authorization. | ADM-07, ADM-009, US-19-02 |
| Reference data: `ReferenceDataSet` and `ReferenceDataItem` with stable codes, localized labels, sort, effective dates, versions; `/api/admin/reference-data/{dataset}`; seed from `profileOptions`; Master Data screen editable. | ADM-08, ADM-014, US-19-01 |
| Execution of approved actions through owning-brick contracts (refund via Payment, export and deletion via PrivacySafety), idempotent with Executing/Completed/Failed and retry. | ADM-015, ADM-04 |
| Support access: request, approve (not by requester), auto-expiry job, revoke, per-resource access audit; `SupportAccessGranted/Revoked` events. | ADM-09, ADM-007, ADM-008 |
| Configuration scopes Platform -> Tenant -> Branch with guardrails, preview of effective config, future scheduling. | ADM-05, ADM-013 |
| Remove or define the dormant `permissions` configuration area (permissions are in Identity) so there is one source of truth. | ADM-01 |
| Unit tests `tests/Matrimony.Admin.Tests` for `ConfigurationDocument`, `BackOfficeCase` and every new rule. | ADM-15 |

### P2

| Gap | IDs |
|-----|-----|
| Break-glass access with short expiry and mandatory post-use review. | ADM-019 |
| Bulk operations with preview and `ADMIN.BULK_OPERATION.APPROVE`. | ADM-016 |
| System health and job queue view (`/api/admin/system-health`, socket for job status). | ADM-14 |
| Tenant console and Branch console screens. | ADM-11, ADM-12 |
| Platform console: flags, reference data, audit, support access, health screens. | ADM-10 |
| History classification filter so sensitive field values are masked. | ADM-020, BR-19-02 |
| Audit search and export; retention decision (open question). | FR-19-05 |
| API-level authorization and cross-tenant security tests. | ADM-15 |
| Rename error codes to `admin.<reason>` (coordinated with the portals). | Decision 5 |

## Dependencies on other bricks

- Identity: delegation limits, actor scope checks, the `ADMIN.*` permission codes (additive catalogue change), `IStaffScopeReader`.
- Tenant resolution (JP7-06, `PlatformTenantContext` placeholder): every scoped rule.
- Profile and Member: a revert handler contract so reverts go through their rules.
- Payment (refunds), PrivacySafety (exports, deletion, restrictions), Tenant (suspension/closure): execution contracts for approved actions.
- Integrations: background job socket for support-access expiry and scheduled configuration.

## Suggested order

1. Secure the brick: remove or protect the scaffold endpoints, add `ADMIN.*` permissions and switch to permission policies, scope history and revert.
2. Append-only admin audit written in the same save as each action.
3. Immutable configuration versions with schema validation, rollback and outbox event.
4. Maker-checker approval workflow (rename `BackOfficeCase` to an action request or extend it) and execution through owning-brick contracts; fix money representation.
5. Revert via owning-brick contract.
6. Reference data, then feature flags.
7. Support access with expiry and per-resource audit, then break-glass.
8. Configuration scopes and guardrails, then tenant and branch consoles, health, bulk operations and security tests.
