# 12. MATCHMAKER

Source: "Start Project System Requirements Baseline — Modules 09 to 20", version 1.0, 05 December 2026. Read [00-platform-baseline.md](00-platform-baseline.md) first for the common rules and the project adaptations.

```text
12.1 PURPOSE

Matchmaker enables human-assisted matchmaking: member assignments,
candidate research, profile/preference assistance, recommendations,
introductions, follow-up tasks and service tracking.

It is not the algorithmic Matching engine, Search, Interest, Shortlist
or CRM. Matchmaker consumes those systems through their contracts and
must not mutate their records without explicit authority.

12.2 ENTITIES

MatchmakerProfile: Id, TenantId, UserId, EmployeeCode, DisplayName,
WorkEmail, WorkPhone, Specializations, Languages, Status (ACTIVE,
INACTIVE, SUSPENDED), CapacityLimit.

MatchmakerAssignment: Id, TenantId, BranchId, MatchmakerUserId,
MemberId, AssignmentType (PRIMARY, SECONDARY, TEMPORARY), Status
(PENDING, ACTIVE, PAUSED, COMPLETED, REVOKED), AssignedAtUtc,
AssignedByUserId, EffectiveFromUtc, EffectiveToUtc, AssignmentReason,
ServiceTier, RowVersion.

MatchmakerDelegation: Id, MemberId, MatchmakerUserId, GrantedByUserId,
PermissionSet, ScopeRestrictions, Status (PENDING, ACTIVE, EXPIRED,
REVOKED), GrantedAtUtc, ExpiresAtUtc, RevokedAtUtc, ConsentReferenceId.

Delegation must specify action-level permission, for example: - View
selected Profile sections. - View Preferences. - Search on behalf of
member. - Add to Shortlist. - View Shortlist. - Send Interest. -
Withdraw Interest. - Request information. - View Interest response. -
Participate in Chat only if a separately approved feature. No
high-impact action is inferred from general matchmaker assignment.

MatchmakerTask: Id, TenantId, BranchId, MemberId, AssignedToUserId,
TaskType (PROFILE_REVIEW, PREFERENCE_REVIEW, CANDIDATE_SEARCH,
FOLLOW_UP, FAMILY_CALL, INTRODUCTION, VERIFICATION_FOLLOW_UP, CUSTOM),
Title, Description, Priority, Status (OPEN, IN_PROGRESS, WAITING,
COMPLETED, CANCELLED), DueAtUtc, CompletedAtUtc, CreatedByUserId.

MatchmakerRecommendation: Id, MemberId, CandidateMemberId,
MatchmakerUserId, AssignmentId, Source (SEARCH, MATCHING, MANUAL),
Status (PROPOSED, PRESENTED, ACCEPTED_FOR_REVIEW, REJECTED, EXPIRED),
SafeReasonSummary, CreatedAtUtc, PresentedAtUtc. This is workflow
metadata, not a copy of Matching result or Shortlist.

MatchmakerIntroduction: Id, MemberAId, MemberBId, MatchmakerUserId,
AssignmentId, Status (DRAFT, PROPOSED, APPROVED_BY_A, APPROVED_BY_B,
READY, CANCELLED, COMPLETED), InterestReferenceId, ConsentReferences,
timestamps.

MatchmakerActivity: ActorUserId, RepresentedMemberId, AssignmentId,
Action, TargetReference, Timestamp, CorrelationId.

MatchmakerCapacity: UserId, BranchId, Capacity, ActiveCaseCount,
AvailabilityStatus, EffectiveFromUtc, EffectiveToUtc.

12.3 WORKFLOWS

Assignment: - Authorized branch/tenant operator assigns active
matchmaker. - Validate tenant, branch, member eligibility and
capacity. - Validate member consent/delegation before sensitive
access. - Record assignment history. - Reassignment closes or pauses old
assignment. - Revocation/expiry immediately removes delegated
permissions.

Member assistance: - View only permitted Profile/Preference fields. -
Identify incomplete sections. - Never invent personal facts; member
confirms every profile change. - Record assistance activity.

Candidate discovery: - Use Search to discover candidates. - Use Matching
to retrieve score/explanation where authorized. - Do not change saved
Preferences when applying manual filters. - Respect blocks, visibility
and tenant rules. - Record internal recommendation; do not notify
candidate merely because a matchmaker proposed them. - Add to member
Shortlist only with explicit delegation.

Interest: - Send Interest only if delegation and policy explicitly
permit. - Record matchmaker actor and represented member. - Recipient
response is handled by Interest. - Matchmaker cannot forge
accept/decline.

Tasks/SLA: - Task types, priority, owner, due date, outcome and
history. - Reassignment audited. - SLA uses branch business
hours/timezone. - Define whether WAITING pauses SLA. - Overdue tasks are
escalated by configured rules. - Service tier must align with
Subscription entitlements; Matchmaker stores operational service
definition only.

12.4 APIS

Base: /api/v1/matchmakers POST /profiles; GET /profiles; GET/PUT
/profiles/{id} POST /assignments; GET /assignments; GET
/assignments/{id} POST /assignments/{id}/pause; /complete; /revoke;
/reassign GET /members/{memberId}/workspace POST
/members/{memberId}/tasks; GET /tasks; PUT /tasks/{id}; POST
/tasks/{id}/complete POST /members/{memberId}/recommendations; GET
/members/{memberId}/recommendations POST /recommendations/{id}/present;
POST /recommendations/{id}/record-response POST /introductions; GET
/introductions; POST /introductions/{id}/approve; /cancel POST
/members/{memberId}/delegations; GET /members/{memberId}/delegations;
POST /delegations/{id}/revoke GET /capacity; GET /performance; GET
/members/{memberId}/activity

12.5 FRONTEND/PERMISSIONS

Matchmaker workspace: assigned members, profile/preference summary,
candidate search, matching explanations, proposed candidates,
tasks/calendar, Interest status, delegation scope, activity and
workload.

Member portal: assigned matchmaker, active delegation, revoke/request
reassignment, proposed candidates and responses.

Permissions: MATCHMAKER.PROFILE.VIEW, MATCHMAKER.ASSIGNMENT.CREATE,
MATCHMAKER.ASSIGNMENT.VIEW, MATCHMAKER.ASSIGNMENT.REASSIGN,
MATCHMAKER.ASSIGNMENT.REVOKE, MATCHMAKER.MEMBER.WORKSPACE.VIEW,
MATCHMAKER.TASK.CREATE, MATCHMAKER.TASK.UPDATE,
MATCHMAKER.TASK.COMPLETE, MATCHMAKER.CANDIDATE.SEARCH,
MATCHMAKER.RECOMMENDATION.CREATE, MATCHMAKER.RECOMMENDATION.PRESENT,
MATCHMAKER.INTRODUCTION.CREATE, MATCHMAKER.INTEREST.SEND,
MATCHMAKER.DELEGATION.VIEW, MATCHMAKER.DELEGATION.MANAGE,
MATCHMAKER.ACTIVITY.VIEW, MATCHMAKER.REPORT.VIEW.

12.6 ACCEPTANCE/JIRA

MM-001 only active matchmaker receives new assignment. MM-002 assignment
is tenant/branch-scoped. MM-003 delegation checked before sensitive
access. MM-004 revocation immediately blocks action. MM-005 actual actor
and represented member recorded. MM-006 matchmaker cannot edit
Preferences without permission. MM-007 manual search does not mutate
Preferences. MM-008 internal recommendation does not notify candidate.
MM-009 recommendation is not Interest. MM-010 Shortlist addition
requires delegation. MM-011 Interest send requires explicit permission.
MM-012 matchmaker cannot forge member response. MM-013 reassignment
preserves history. MM-014 capacity enforced. MM-015 SLA uses branch
timezone/business hours. MM-016 internal notes are restricted. MM-017
cross-tenant access denied. MM-018 member can revoke delegation. MM-019
activity audited.

Stories: MM-01 profile; MM-02 assignment lifecycle; MM-03 delegation;
MM-04 workspace; MM-05 Search integration; MM-06 Matching integration;
MM-07 recommendation; MM-08 presentation/response; MM-09 Interest
integration; MM-10 tasks/SLA; MM-11 capacity; MM-12 member consent UI;
MM-13 admin UI; MM-14 audit/security tests.
```
