# 11. BRANCH

Source: "Start Project System Requirements Baseline — Modules 09 to 20", version 1.0, 05 December 2026. Read [00-platform-baseline.md](00-platform-baseline.md) first for the common rules and the project adaptations.

```text
11.1 PURPOSE

Branch is a physical, regional or virtual operational unit within a
Tenant. It organizes local staff, member servicing, assignments,
operating hours and approved branch-level configuration. A branch
transfer must not create a new Member or Identity.

11.2 ENTITIES

Branch: Id, TenantId, BranchCode unique within tenant, Name,
Description, BranchType (HEAD_OFFICE, REGIONAL, LOCAL, FRANCHISE_UNIT,
VIRTUAL), Status (DRAFT, ACTIVE, INACTIVE, SUSPENDED, CLOSED), Address
fields, CountryCode, protected coordinates if required, Phone, Email,
TimeZoneId, IsHeadOffice, OpenedAtUtc, ClosedAtUtc, audit, RowVersion.

BranchUser: Id, TenantId, BranchId, UserId, role assignment, Status,
IsPrimaryBranch, AssignedAtUtc, RemovedAtUtc. User must be an active
TenantUser.

BranchMemberAssignment: Id, TenantId, BranchId, MemberId, AssignmentType
(HOME_BRANCH, SERVICING_BRANCH, REGISTRATION_BRANCH), IsPrimary,
EffectiveFromUtc, EffectiveToUtc, AssignedByUserId, ReasonCode, Status.

BranchTransfer: Id, TenantId, MemberId, FromBranchId, ToBranchId,
RequestedByUserId, ApprovedByUserId, ReasonCode, Status (REQUESTED,
APPROVED, REJECTED, COMPLETED, CANCELLED), RequestedAtUtc,
CompletedAtUtc.

BranchConfiguration: Id, TenantId, BranchId, ConfigurationKey,
TypedValueJson, Version, EffectiveFromUtc, UpdatedByUserId.

BranchOperatingHours: Id, BranchId, DayOfWeek, OpensAtLocal,
ClosesAtLocal, IsClosed, HolidayCalendarReference. Must support timezone
and overnight hours.

BranchStatusHistory and BranchAudit are append-only.

11.3 RULES

-   Branch belongs to exactly one Tenant.
-   BranchCode unique within tenant.
-   At most one active head office unless explicitly configured
    otherwise.
-   Branch cannot activate under suspended/closed tenant.
-   Branch users must be active tenant users.
-   A member has one primary home branch per tenant by default;
    servicing branch may be multiple if policy permits.
-   Member transfer preserves MemberId, Identity linkage, Profile and
    historical records.
-   Branch closure requires disposition/reassignment of staff, members
    and open tasks.
-   Branch cannot override platform privacy/safety requirements.

11.4 MEMBER TRANSFER WORKFLOW

1.  Authorized actor requests transfer.
2.  Validate source/destination belong to same tenant unless an approved
    cross-tenant workflow exists.
3.  Both branches must be active.
4.  Check member status, assignment and open work.
5.  Determine source approval/destination acceptance requirements.
6.  Record request and reason.
7.  Approve/reject with authorized actor.
8.  Complete transfer atomically: close prior assignment, create new
    assignment.
9.  Publish event for Member/Matchmaker/CRM projections.
10. Preserve history and notify permitted parties.

11.5 CONFIGURATION

Platform -> Tenant -> Branch. Branch may override local hours, contact
details, permitted branding, local workflow options, approved assignment
rules and allowed local templates. It cannot change tenant ownership,
platform privacy, global verification rules, subscription settlement or
security controls.

11.6 APIS

Base: /api/v1/branches POST /; GET /; GET /{id}; PUT /{id} POST
/{id}/activate; POST /{id}/deactivate; POST /{id}/suspend; POST
/{id}/close GET /{id}/users; POST /{id}/users; DELETE
/{id}/users/{userId} GET /{id}/members POST
/{id}/members/{memberId}/assign POST /{id}/members/{memberId}/transfer
POST /transfers/{id}/approve POST /transfers/{id}/reject POST
/transfers/{id}/complete GET/PUT /{id}/operating-hours GET/PUT
/{id}/configuration POST /{id}/configuration/publish GET /{id}/audit

11.7 FRONTEND/PERMISSIONS

Screens: branch directory/details, staff, member assignments, transfer
queue/history, operating hours, configuration, performance summary.

Permissions: BRANCH.CREATE, BRANCH.VIEW.TENANT, BRANCH.VIEW.ASSIGNED,
BRANCH.UPDATE, BRANCH.ACTIVATE, BRANCH.SUSPEND, BRANCH.CLOSE,
BRANCH.USER.MANAGE, BRANCH.MEMBER.VIEW, BRANCH.MEMBER.ASSIGN,
BRANCH.MEMBER.TRANSFER.REQUEST, BRANCH.MEMBER.TRANSFER.APPROVE,
BRANCH.CONFIG.VIEW, BRANCH.CONFIG.MANAGE, BRANCH.CONFIG.PUBLISH,
BRANCH.AUDIT.VIEW.

11.8 ACCEPTANCE/JIRA

BR-001 unique branch code per tenant. BR-002 branch requires valid
tenant. BR-003 branch cannot activate under suspended tenant. BR-004
branch user must be tenant user. BR-005 unassigned branch access denied.
BR-006 member assignment validates tenant. BR-007 duplicate active
primary assignment prevented. BR-008 transfer approval checks authority.
BR-009 transfer completion atomic. BR-010 MemberId/Profile preserved.
BR-011 transfer history retained. BR-012 branch closure resolves open
work. BR-013 config cannot weaken guardrails. BR-014 hours respect
timezone. BR-015 cross-tenant access denied.

Stories: BR-01 model/schema; BR-02 CRUD/lifecycle; BR-03 staff
assignment; BR-04 member assignment; BR-05 transfer workflow; BR-06
config inheritance; BR-07 operating hours; BR-08 admin UI; BR-09
transfer UI; BR-10 integrations; BR-11 permissions/audit; BR-12
isolation tests.
```
