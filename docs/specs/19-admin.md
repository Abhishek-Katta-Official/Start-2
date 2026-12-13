# 19. ADMIN

Source: "Start Project System Requirements Baseline — Modules 09 to 20", version 1.0, 05 December 2026. Read [00-platform-baseline.md](00-platform-baseline.md) first for the common rules and the project adaptations.

```text
19.1 PURPOSE

Admin is the platform/tenant/branch control plane: role and permission
administration, configuration publication, feature flags, reference
data, controlled high-risk actions, support access and operational
oversight.

Admin does not own or directly write the business entities of other
modules. It calls the owning module’s application interface. Example:
Admin may approve a refund request, but Payment owns and executes the
refund.

19.2 ADMIN SCOPES

Platform Admin: - Global settings, tenant lifecycle, global roles,
platform configuration/policies, feature flags, reference data, audit
and support access.

Tenant Admin: - Tenant staff and scoped roles, branches, branding,
approved tenant config and tenant audit. - Cannot weaken platform
guardrails or see unrelated tenant data.

Branch Admin: - Branch staff, operating hours, approved local settings
and branch-scoped operational views.

19.3 ENTITIES

Role: Id, ScopeType (PLATFORM, TENANT, BRANCH), RoleCode, Name,
Description, IsSystemRole, IsActive, Version.

Permission: PermissionCode, ModuleCode, Action, ResourceScope,
Description, RiskLevel, IsAssignable.

RolePermission: RoleId, PermissionCode. Prefer additive permission
model; avoid ambiguous allow/deny precedence.

UserRoleAssignment: UserId, RoleId, ScopeType, ScopeId,
AssignedByUserId, AssignedAtUtc, ExpiresAtUtc, Status, ReasonCode.

AdminActionRequest: Id, ActionType, TargetReference, RequestedByUserId,
ApprovedByUserId, Status (REQUESTED, APPROVED, REJECTED, EXECUTING,
COMPLETED, FAILED, CANCELLED), Reason, RiskLevel, ApprovalPolicyVersion,
timestamps.

FeatureFlag: Code, Description, DefaultState, ValidatedTargetingRules,
EffectiveFromUtc, EffectiveToUtc, Status, Version, Owner, RiskLevel.
Feature flags must never bypass authorization/privacy.

ReferenceDataSet/Item: DatasetCode, ItemCode, DisplayName, Locale,
SortOrder, Status, Effective dates, Version. Stable code separate from
localized label.

ConfigurationPublication: ModuleCode, ScopeType, ScopeId, Version,
Status (DRAFT, VALIDATED, SCHEDULED, PUBLISHED, ROLLED_BACK),
ChangeSummary, CreatedBy, ApprovedBy, EffectiveAtUtc.

SupportAccessGrant: SupportUserId, TenantId, Reason, TicketReference,
Permissions, StartAtUtc, ExpiresAtUtc, ApprovedByUserId, Status. Default
no access; all accessed resources audited.

AdminAudit: Actor, scope, action, target, safe before/after diff,
reason, timestamp, correlation.

19.4 AUTHORIZATION MODEL

Use RBAC plus resource/attribute checks: - User role and scope. -
TenantId and BranchId. - Member ownership. - Assignment/delegation. -
Resource status. - Data classification. - Purpose of access. -
Time-bound support grant.

Authorization steps: authenticate; resolve role; resolve scope; check
permission; check resource ownership; check delegation/assignment; check
field policy; audit sensitive access; execute.

No unrestricted access to every private profile or conversation just
because someone is platform administrator. High-risk support access is
just-in-time, scoped, time-limited, justified and audited.

19.5 APPROVAL AND CONFIGURATION

Maker-checker approval may be required for tenant closure/suspension,
exceptional refunds, global policy publication, permission escalation,
sensitive export, permanent restrictions, support access and bulk
operations.

-   Requester cannot approve own action where segregation is required.
-   Approval records reason and policy version.
-   Execution idempotent and recoverable.
-   Failed execution visible and retryable.
-   Emergency break-glass access expires and receives post-use review.

Configuration: - Typed/schema-validated values. - Platform -> Tenant ->
Branch inheritance. - Immutable published versions. - Cross-property
validation. - Preview/effective config. - Future scheduling. - Rollback
by publishing new version. - No arbitrary SQL, scripts or code
execution. Feature flags support rollout/kill switch but never act as
permission.

19.6 APIS

Base: /api/v1/admin GET /users GET/POST /roles; PUT /roles/{id} GET
/permissions POST /role-assignments; DELETE /role-assignments/{id} POST
/action-requests; GET /action-requests POST
/action-requests/{id}/approve; /reject; /execute GET/POST
/feature-flags; PUT /feature-flags/{code}; POST
/feature-flags/{code}/publish GET/POST/PUT /reference-data/{dataset} GET
/configurations POST /configurations/{id}/validate; /publish POST
/support-access-requests GET /support-access-requests POST
/support-access-requests/{id}/approve; /revoke GET /audit GET
/system-health

19.7 FRONTEND/PERMISSIONS

Platform console: platform overview, tenants, roles, configuration,
flags, reference data, moderation links, financial approval links,
audit, job queues, health, support access. Tenant console: tenant
users/roles, branches, branding, config, subscription summary, reports,
audit. Branch console: staff, hours, local settings, assigned member
operations and queues.

Permissions: ADMIN.DASHBOARD.VIEW, ADMIN.USER.VIEW, ADMIN.ROLE.MANAGE,
ADMIN.PERMISSION.VIEW, ADMIN.ROLE.ASSIGN, ADMIN.ACTION.REQUEST,
ADMIN.ACTION.APPROVE, ADMIN.CONFIG.VIEW, ADMIN.CONFIG.MANAGE,
ADMIN.CONFIG.PUBLISH, ADMIN.FEATURE_FLAG.MANAGE,
ADMIN.REFERENCE_DATA.MANAGE, ADMIN.SUPPORT_ACCESS.REQUEST,
ADMIN.SUPPORT_ACCESS.APPROVE, ADMIN.SUPPORT_ACCESS.REVOKE,
ADMIN.AUDIT.VIEW, ADMIN.SYSTEM_HEALTH.VIEW,
ADMIN.BULK_OPERATION.APPROVE.

19.8 ACCEPTANCE/JIRA

ADM-001 cannot assign permission not held/delegable. ADM-002 tenant
admin cannot assign platform role. ADM-003 branch admin cannot cross
branch by URL manipulation. ADM-004 role scope and expiry enforced.
ADM-005 high-risk action requires approval. ADM-006 maker-checker
separation enforced. ADM-007 support access expires automatically.
ADM-008 support access audited per resource. ADM-009 feature flag cannot
bypass authorization. ADM-010 config validated before publish. ADM-011
published config immutable. ADM-012 rollback publishes new version.
ADM-013 tenant cannot weaken guardrails. ADM-014 reference codes stable.
ADM-015 owning module executes business action. ADM-016 bulk action
previewed and permissioned. ADM-017 audit protected from ordinary
modification. ADM-018 cross-tenant data not exposed. ADM-019 break-glass
reviewed. ADM-020 secrets never exposed.

Stories: ADM-01 roles/permissions; ADM-02 scoped assignments; ADM-03
RBAC/ABAC; ADM-04 approval workflow; ADM-05 config control plane; ADM-06
validation/publication; ADM-07 flags; ADM-08 reference data; ADM-09
support access; ADM-10 platform UI; ADM-11 tenant UI; ADM-12 branch UI;
ADM-13 audit; ADM-14 health/jobs; ADM-15 security tests.
```

## Project addition: portal experiences (BL-18-15 to BL-18-17)

The Admin brick owns which Public Portal structure (Royal, Premium or Classic) members see. Full specification: [experiences.md](experiences.md) section 7.

- `admin.experience_values`: the experience is one of `royal`, `premium`, `classic`; anything else is refused with `admin.experience_unknown` (400).
- `admin.experience_platform_default`: the platform default is the `experience` property of the published `portal-ui/public` document; it follows the existing draft, publish and discard flow and version history.
- `admin.experience_scope`: tenant and branch overrides are `PortalExperienceOverride` rows; staff change them only inside their own scope (`IStaffScopeReader`), otherwise `admin.experience_forbidden` (403).
- `admin.experience_branch_requires_allow`: a branch override exists only when its tenant allows branch overrides, otherwise `admin.experience_branch_override_disabled` (409).
- `admin.experience_resolution`: preview token, then branch, then tenant, then platform default, then `royal`; the member's placement is read on the server through `IMemberPlacementReader`, never taken from the request.
- `admin.experience_concurrency`: updates carry `expectedVersion`; a stale version returns `admin.experience_conflict` (409).
- `admin.experience_preview_token`: preview tokens are time-limited (30 minutes) data-protection tokens carrying only portal and experience; expired or tampered tokens are ignored (the resolution falls through) and the preview-token endpoint never returns member data.
- `admin.experience_audit`: every change writes an `AuditEntry` with actor, level, tenant, branch, old and new value.
- No per-member experience.
