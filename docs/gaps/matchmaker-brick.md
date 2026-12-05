# Matchmaker brick: gaps

This file compares "12. Matchmaker" ([docs/specs/12-matchmaker.md](../specs/12-matchmaker.md), baseline [00-platform-baseline.md](../specs/00-platform-baseline.md)) and the brick's `REQUIREMENTS.md` with the code in `src/Bricks/12.Matchmaker`. The spec's stories are MM-01 to MM-14 and its acceptance criteria MM-001 to MM-019. Almost none of the spec is built: the brick holds a read-only staff directory, and the assisted-matchmaking behaviour that does exist lives in other bricks (Member, Matching, Interest, Shortlist) without assignment or delegation checks.

Overall coverage: about 10% (1 of 8 entities partly modelled, 0 of 14 stories done, 2 of 19 acceptance criteria partly met).

Last reviewed: 2026-12-05.

## Decisions to take (project adaptations)

| # | Decision | What the code should do |
|---|----------|-------------------------|
| 1 | Routes | The spec uses `/api/v1/matchmakers`. Use `/api/matchmakers/...` (no version), as every other brick. |
| 2 | Database | The spec recommends PostgreSQL. Use SQL Server with **one schema per brick**: the brick must move from schema `crm` to its own schema (e.g. `matchmaker`), see "Contradictions in current code". |
| 3 | Error codes | `matchmaker.<reason>` through `BusinessRuleException` (`matchmaker.capacity_reached`, `matchmaker.delegation_missing`, `matchmaker.not_active`, `matchmaker.forbidden`, `matchmaker.concurrent_change`) instead of upper-case names. |
| 4 | Frontend | Expo portals instead of React web: matchmaker workspace in the Data Entry Portal, member consent and delegation UI in the Public Portal, capacity and assignment administration in the Data Entry (branch admin) and Metadata portals. |
| 5 | User id as key | Assignments, delegations and recommendations should key on the matchmaker's **user id** (`MatchmakerUserId`) as the spec and CLAUDE.md say; today `MemberAccount.MatchmakerId` stores the `MatchmakerStaff` record id. |
| 6 | Notifications and jobs | SLA escalation and overdue checks through `IBackgroundJobScheduler`; reminders and presentation notices through `INotificationDispatcher`, never a vendor. |
| 7 | Cross-brick data | Member placement and status through `IMemberPlacementReader` / `IMemberStatusReader`, staff scope through `IStaffScopeReader`, consent through `IMemberConsentReader`, branch business hours through a new Branch contract; Search, Matching, Shortlist and Interest actions are called through their services' contracts and must check a new `IMatchmakerDelegationReader` (SharedKernel) implemented by this brick. |

## What exists today

| Area | Status | Evidence |
|------|--------|----------|
| Staff directory entity | Partial | `Matrimony.Matchmaker.Domain/Entities/MatchmakerStaff.cs` (TenantId, BranchId, UserId, DisplayName, Languages, YearsOfExperience, Status Pending/Active/Archived; `ITenantScoped`, `AuditableEntity`), enum stored as string in `Persistence/Configurations/MatchmakerStaffConfiguration.cs`, three seeded matchmakers in `Persistence/Seeds/MatchmakerStaffSeed.cs`, migrations `InitialCreate` and `JourneyPhases1And2`. No EmployeeCode, WorkEmail, WorkPhone, Specializations, CapacityLimit or Suspended/Inactive status. |
| Read endpoints | Partial | `Matrimony.Matchmaker.Api/Endpoints/MatchmakerEndpoints.cs`: `GET /api/matchmakers?branchId`, `GET /me` (Staff), `GET /{id}`, `GET /statistics`. No create, update, suspend or any write. |
| MCP tools | Partial | `Matrimony.Matchmaker.Mcp/Tools/MatchmakerTools.cs`: `matchmaker_list`, `matchmaker_find`, `matchmaker_calculate_statistics` (read-only). |
| Single assignment (outside the brick) | Partial | `Member.Domain/Entities/MemberAccount.cs` `AssignBureau(branchId, matchmakerId)` sets one `MatchmakerId`; `PUT /api/members/me/bureau` (member picks a matchmaker) and `PUT /api/members/users/{userId}/bureau` (staff, `StaffMemberEndpoints.cs`); `GET /api/members/assigned?matchmakerId` (Staff). `PlanSubscription.MatchmakerId` in Subscription records the matchmaker chosen with the BUREAU_SERVICE plan. No type, status, effective dates, reason, history or capacity. |
| Manual recommendation (outside the brick) | Partial | Matching `MatchOverride` (Pin/Hide with note, `MatchmakerUserId`) under `/api/matching/overrides` (Staff policy), Data Entry Portal Curate screen (`apps/data-entry-portal/src/app/curation.tsx`, `components/curation/*`). It feeds the member's daily recommendations directly: no Proposed → Presented → response workflow. |
| On-behalf interests (outside the brick) | Partial | Interest `InterestActor` records actor and represented member (`Interest.Domain/Values/InterestActor.cs`, `InterestSource.Matchmaker`); `/api/interests/members/{memberUserId}` requires `INTEREST.MATCHMAKER.MANAGE` or member access; `InterestActionService` checks `INTEREST.MATCHMAKER.SEND`. Data Entry Portal Interests screen (`apps/data-entry-portal/src/app/engagement.tsx`, `components/engagement/*`). |
| On-behalf shortlist (outside the brick) | Partial | Shortlist `AssistedShortlistEndpoints.cs` (`/api/shortlists/members/{memberUserId}`, Staff policy) records `AddedByUserId`. |
| Staff search for a member (outside the brick) | Partial | Search `/api/search/members/{memberUserId}` (`SEARCH.MATCHMAKER.EXECUTE` or member access); manual filters do not change saved preferences (Search reads the active version through `IMatchPreferenceSource`). |
| Member access grants (overlap with delegation) | Partial | Member `MemberAccessGrant` (scope Membership/Profile/Communication/FullManagement, expiry, revoke, granted-by) and `IMemberAccessReader.CanActForAsync(..., MemberAccessArea)`. These are coarse areas, not the spec's action-level permission set, have no consent reference and are not linked to an assignment. |
| Workspace and member list (portal) | Partial | `apps/data-entry-portal/src/hooks/useWorkspace.ts`, `helpers/scopeMembers.ts`, `hooks/useCurationMembers.ts` filter members by `matchmakerId === myMatchmaker.id` **on the client**; api-client `bureauApi.listMatchmakers`, `readMyMatchmakerRecord` (`packages/api-client/src/apis/bureauApi.ts`), `membersApi.listAssigned`. |
| Member-side selection (portal) | Partial | Public Portal `apps/public-portal/src/app/bureau.tsx`, `components/bureau/MatchmakerStep.tsx`, `hooks/useMatchmakerSelection.ts`: pick branch and matchmaker, subscribe; shows "Your matchmaker is working for you". No delegation, revoke or reassignment request. |
| Permissions | Missing | No `MATCHMAKER.*` permission in `Identity.Domain/Catalogue/PermissionCatalogue.cs`. The Matchmaker role (`RoleCatalogue.cs`) gets branch-wide `MEMBER.*`, `MATCHING.OVERRIDE.MANAGE`, `INTEREST.MATCHMAKER.*`, `PREFERENCE.MATCHMAKER.*`, `SEARCH.MATCHMAKER.EXECUTE`. |
| Unit tests | Missing | No `tests/Matrimony.Matchmaker.Tests`. |

## Contradictions in current code

1. **Shared schema.** `MatchmakerDbContext.SchemaName = "crm"` is the same schema as `CrmDbContext` (brick 13). Migration history tables differ (`__MatchmakerDbContextMigrations`), so it works, but it breaks "each brick owns its own schema" and the README and REQUIREMENTS repeat it.
2. **Anonymous staff directory.** `GET /api/matchmakers`, `/{id}` and `/statistics` have no `RequireAuthorization` and return `TenantId` and the staff `UserId` across every tenant (tenant filter is still `PlatformTenantContext`). The Public Portal needs a safe public projection; the identifiers should not be public.
3. **Assignment without validation.** A member can assign any `matchmakerId` to themselves through `PUT /api/members/me/bureau`; Member cannot check that the matchmaker exists, is Active, belongs to the branch or has capacity (MM-001, MM-002, MM-014). Subscription's BUREAU_SERVICE plan has the same gap.
4. **Record id versus user id.** `MemberAccount.MatchmakerId` holds the `MatchmakerStaff.Id`, while `MatchOverride.MatchmakerUserId`, `InterestActor.UserId` and `AddedByUserId` hold user ids. Cross-brick joins need the brick's record, against the "user id is the shared key" rule.
5. **Access comes from role and branch, not assignment.** Any matchmaker in the branch can edit any member's profile and preferences, add overrides, shortlist and send or answer interests (`AuthorizationPolicies.Staff` on shortlist and override endpoints; branch scope in `MemberAccessGuard`). The spec says "no high-impact action is inferred from general matchmaker assignment" (MM-003, MM-010, MM-011). Backlog BL-13-06 already asks for an `IMatchmakerAssignmentSource` contract.
6. **Responses on behalf.** `InterestActionService` lets `INTEREST.MATCHMAKER.MANAGE` accept and decline for the member. The actor is recorded, so the response is not forged, but MM-012 expects acceptance to come from the member (or an explicit delegation), not from a staff permission.
7. **Client-side scoping.** "My members" is filtered in the browser (`scopeMembers`); `GET /api/members/assigned?matchmakerId=` lets any staff list another matchmaker's members.
8. **Stale docs.** `README.md` lists `POST /api/matchmakers` and `matchmaker_create`, which do not exist, and `GET /me` is not listed.

## Coverage by spec section

### Entities (12.2)

| Entity | Status | Notes |
|--------|--------|-------|
| MatchmakerProfile | Partial | As `MatchmakerStaff`; missing EmployeeCode, WorkEmail, WorkPhone, Specializations (list), CapacityLimit, Inactive/Suspended status, create/update. |
| MatchmakerAssignment | Missing | Only `MemberAccount.MatchmakerId` in Member. No type (Primary/Secondary/Temporary), status, effective dates, reason, service tier, assigned-by, RowVersion, history. |
| MatchmakerDelegation | Missing | `MemberAccessGrant` covers areas, not actions; no consent reference, scope restrictions or Pending status. |
| MatchmakerTask | Missing | No tasks (also BL-16-02 in CRM backlog). |
| MatchmakerRecommendation | Missing | `MatchOverride` in Matching is the nearest; no workflow status or presentation. |
| MatchmakerIntroduction | Missing | |
| MatchmakerActivity | Missing | Actor is recorded per brick (Interest, Shortlist, Matching overrides, field history) but there is no matchmaker activity log or correlation id. |
| MatchmakerCapacity | Missing | |

### Workflows (12.3)

| Workflow | Status | Notes |
|----------|--------|-------|
| Assignment | Missing | No operator-driven assign with tenant, branch, eligibility and capacity checks; reassignment overwrites `MatchmakerId` (field history only via `IChangeTracked`); no revocation or expiry. |
| Member assistance | Partial | Staff edit profile and preferences through Profile and Preferences staff endpoints (with field history); no "member confirms every profile change" step and no restriction to permitted fields per delegation. |
| Candidate discovery | Partial | Search on behalf exists and does not mutate preferences (MM-007 met by Search); Matching explanations visible to staff; no internal recommendation record; shortlist addition without delegation. |
| Interest | Partial | Actor and represented member recorded; gated by role permission, not delegation. |
| Tasks / SLA | Missing | No tasks, business hours, timezone, WAITING pause rule, escalation or service-tier alignment with Subscription entitlements. |

### APIs (12.4)

| Endpoint group | Status |
|----------------|--------|
| `/profiles` (create, list, get, update) | Partial: list and get only at `/api/matchmakers` and `/{id}`. |
| `/assignments` (create, list, get, pause, complete, revoke, reassign) | Missing (Member's `/bureau` endpoints are the stand-in). |
| `/members/{memberId}/workspace` | Missing (assembled in the portal from several bricks). |
| `/members/{memberId}/tasks`, `/tasks`, `/tasks/{id}/complete` | Missing |
| `/members/{memberId}/recommendations`, `/recommendations/{id}/present`, `/record-response` | Missing |
| `/introductions`, `/approve`, `/cancel` | Missing |
| `/members/{memberId}/delegations`, `/delegations/{id}/revoke` | Missing |
| `/capacity`, `/performance`, `/members/{memberId}/activity` | Missing (`/statistics` gives only counts by status). |

### Frontend and permissions (12.5)

| Item | Status | Notes |
|------|--------|-------|
| Matchmaker workspace: assigned members | Partial | Data Entry Workspace, Curate and Interests screens (client-side filter). |
| Profile/preference summary, candidate search, matching explanations | Partial | Edit member screen and Search for member, Curate screen. |
| Proposed candidates, tasks/calendar, delegation scope, activity, workload | Missing | |
| Interest status | Partial | Interests screen (`AssistedInterestList.tsx`). |
| Member portal: assigned matchmaker | Partial | Notice only; no matchmaker name or contact. |
| Member portal: active delegation, revoke, request reassignment, proposed candidates and responses | Missing | |
| Admin UI (assign, reassign, capacity, profiles) | Missing | |
| `MATCHMAKER.*` permissions (18) | Missing | Not in the Identity catalogue. |
| Events `MatchmakerAssigned`, `MatchmakerAssignmentRevoked`, `DelegationGranted`, `DelegationRevoked`, `MatchmakerTaskCompleted` | Missing | No outbox in the brick. |

### Acceptance criteria (12.6)

| ID | Criterion | Status |
|----|-----------|--------|
| MM-001 | Only an active matchmaker receives a new assignment | Missing (contradiction 3) |
| MM-002 | Assignment is tenant/branch-scoped | Missing |
| MM-003 | Delegation checked before sensitive access | Missing (contradiction 5) |
| MM-004 | Revocation immediately blocks action | Missing for matchmakers (`MemberAccessGrant` revocation works for linked users) |
| MM-005 | Actual actor and represented member recorded | Partial (Interest, Shortlist, overrides, field history; no matchmaker activity log) |
| MM-006 | Cannot edit Preferences without permission | Partial (`PREFERENCE.MATCHMAKER.EDIT`, non-negotiable criteria protected; not assignment-scoped) |
| MM-007 | Manual search does not mutate Preferences | Done by Search (no matchmaker-side test) |
| MM-008 | Internal recommendation does not notify candidate | Missing (no recommendation entity; overrides do not notify, untested) |
| MM-009 | Recommendation is not Interest | Missing (no recommendation entity) |
| MM-010 | Shortlist addition requires delegation | Missing |
| MM-011 | Interest send requires explicit permission | Partial (role permission, not delegation) |
| MM-012 | Cannot forge member response | Partial (contradiction 6) |
| MM-013 | Reassignment preserves history | Missing |
| MM-014 | Capacity enforced | Missing |
| MM-015 | SLA uses branch timezone and business hours | Missing |
| MM-016 | Internal notes restricted | Missing |
| MM-017 | Cross-tenant access denied | Missing (contradiction 2; tenant resolution JP7-06) |
| MM-018 | Member can revoke delegation | Missing |
| MM-019 | Activity audited | Missing |

### Stories

| Story | Title | Status |
|-------|-------|--------|
| MM-01 | Matchmaker profile | Partial (read-only directory) |
| MM-02 | Assignment lifecycle | Missing |
| MM-03 | Delegation | Missing |
| MM-04 | Workspace | Partial (portal-only) |
| MM-05 | Search integration | Partial (in Search, not delegation-checked) |
| MM-06 | Matching integration | Partial (overrides in Matching) |
| MM-07 | Recommendation | Missing |
| MM-08 | Presentation and response | Missing |
| MM-09 | Interest integration | Partial |
| MM-10 | Tasks and SLA | Missing |
| MM-11 | Capacity | Missing |
| MM-12 | Member consent UI | Missing |
| MM-13 | Admin UI | Missing |
| MM-14 | Audit and security tests | Missing |

## Gaps

### P0

| Area | Gap | IDs |
|------|-----|-----|
| Own schema | Move from `crm` to a `matchmaker` schema with a new migration (tables move, seed kept). | MM-01 |
| Lock down the directory | Require authorization on `/api/matchmakers` reads; add a public-safe projection (name, languages, experience) for the Public Portal; scope lists to the caller's tenant/branch. | MM-017, MM-01 |
| Matchmaker profile | Add EmployeeCode, WorkEmail, WorkPhone, Specializations, Status Active/Inactive/Suspended, CapacityLimit; create/update/suspend endpoints and MCP tools. | MM-01 |
| Assignment aggregate | `MatchmakerAssignment` with type, status Pending/Active/Paused/Completed/Revoked, effective dates, reason, service tier, RowVersion; assign, pause, complete, revoke, reassign with rules in `Domain/Rules`; history kept; outbox events `MatchmakerAssigned`, `MatchmakerAssignmentRevoked`. Validate active matchmaker, tenant/branch (`IStaffScopeReader`, `IMemberPlacementReader`), member eligibility (`IMemberStatusReader`). | MM-02, MM-001, MM-002, MM-013 |
| Capacity | `MatchmakerCapacity` (or capacity on the profile) and active case count; refuse over capacity with an audited supervisor override (REQUIREMENTS acceptance). | MM-11, MM-014 |
| Delegation | `MatchmakerDelegation` with action-level permission set, scope restrictions, consent reference, expiry, revoke; `IMatchmakerDelegationReader` in SharedKernel so Profile, Preferences, Search, Shortlist, Interest and Matching can check it; revoke and assignment end take effect immediately. | MM-03, MM-003, MM-004, MM-010, MM-011 |
| Permissions | Add the 18 `MATCHMAKER.*` permissions to the Identity catalogue and roles (Identity brick work) and protect every endpoint; check assignment and delegation in services, not only roles. | MM-14, MM-017 |
| Single source of assignment | Make Member's `/bureau` endpoints delegate to (or be replaced by) the Matchmaker assignment, and key on the matchmaker user id; a Member contract or event keeps `MemberAccount.MatchmakerId` in step during migration. | MM-02 |

### P1

| Area | Gap | IDs |
|------|-----|-----|
| Workspace endpoint | `GET /api/matchmakers/members/{memberUserId}/workspace` aggregating profile/preference summary, assignment, delegation scope, tasks, recommendations and interest status through contracts; server-side "my members". | MM-04 |
| Recommendations | `MatchmakerRecommendation` (Source Search/Matching/Manual, Proposed → Presented → AcceptedForReview/Rejected/Expired, safe reason summary); present and record-response endpoints; never notify the candidate; never create an Interest. Decide how it relates to Matching `MatchOverride`. | MM-07, MM-08, MM-008, MM-009 |
| Interest and Shortlist integration | Delegation checks inside Interest and Shortlist (owning bricks) before on-behalf send, shortlist add and responses. | MM-09, MM-05, MM-011, MM-012, MM-010 |
| Tasks and SLA | `MatchmakerTask` with types, priority, status, due date, outcome and history; SLA in branch timezone and business hours (needs a Branch contract), WAITING pause rule, overdue escalation job. | MM-10, MM-015 |
| Activity and audit | `MatchmakerActivity` (actor, represented member, assignment, action, target, correlation id) written in the same save as every change; `GET /members/{memberUserId}/activity`; internal notes restricted by permission. | MM-005, MM-016, MM-019 |
| Member consent UI | Public Portal: assigned matchmaker card, active delegation with scope, grant and revoke, request reassignment, proposed candidates with responses. | MM-12, MM-018 |
| Admin UI | Data Entry (branch admin): assign, reassign, pause, revoke, capacity and workload; Metadata Portal: matchmaker profiles and capacity limits. | MM-13 |
| Unit tests | `tests/Matrimony.Matchmaker.Tests` for assignment, capacity, delegation, recommendation and task rules. | MM-14 |

### P2

| Area | Gap | IDs |
|------|-----|-----|
| Introductions | `MatchmakerIntroduction` (Draft → Proposed → ApprovedByA/B → Ready → Completed/Cancelled) with consent references and interest reference. | MM-09 |
| Performance and reporting | `GET /performance`, `GET /capacity` and metrics for the Reporting brick. | MM-11, FR-12-05 |
| Service tier | Align service tier with Subscription entitlements through `IFeatureGate` (`MATCHMAKER_ASSISTANCE`). | MM-10 |
| Security and integration tests | API-level authorization, cross-tenant and revocation tests. | MM-14, MM-017 |
| Docs | Fix README (schema, `POST /api/matchmakers`, `matchmaker_create`), refresh REQUIREMENTS from this spec. | MM-01 |

## Dependencies on other bricks

- Identity: `MATCHMAKER.*` permissions and role grants; `IStaffScopeReader` already exists.
- Member: status, placement and eligibility readers exist; the `/bureau` assignment and `MatchmakerId` must move to or follow this brick; `MemberAccessGrant` overlaps delegation and needs a decision (extend it or keep delegation here).
- Branch: business hours and timezone contract for SLA (not available).
- Interest, Shortlist, Search, Matching, Profile, Preferences: must call `IMatchmakerDelegationReader` before on-behalf actions (their own brick work).
- Subscription: service tier through `IFeatureGate`.
- Notification: presentation and task reminders through `INotificationDispatcher`.
- Tenant: real tenant resolution (JP7-06) for MM-017.

## Suggested implementation order

1. Own schema, authorization on the existing endpoints, profile fields and statuses, permissions in Identity (P0 hygiene, MM-01).
2. Assignment aggregate with capacity, history, outbox events and unit tests; switch Member's `/bureau` flow to it (MM-02, MM-11).
3. Delegation with the SharedKernel reader, member grant/revoke endpoints and Public Portal consent UI (MM-03, MM-12).
4. Delegation checks in Interest, Shortlist, Search and Matching overrides (owning bricks; MM-05, MM-06, MM-09).
5. Workspace endpoint and server-side "my members", activity log (MM-04, MM-019).
6. Recommendations with presentation and response (MM-07, MM-08).
7. Tasks and SLA with escalation job (MM-10).
8. Admin UI, introductions, performance and security tests (MM-13, MM-14).
