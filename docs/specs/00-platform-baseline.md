# Platform baseline for modules 09 to 20

Source: "Start Project System Requirements Baseline — Modules 09 to 20", version 1.0, 05 December 2026.

## Project adaptations

The spec targets .NET 8, PostgreSQL and `/api/v1` routes. This project keeps its own decisions (see CLAUDE.md): .NET 10, SQL Server (schema per brick), routes `/api/<route>` without a version, error codes `<brick>.<reason>` returned by `BusinessRuleException`, React Native (Expo) portals instead of React web, integration sockets for every vendor. Where the spec and CLAUDE.md disagree, follow CLAUDE.md and record the difference under "Decisions taken" in the brick's `docs/gaps` file.

## 0. PLATFORM CONTEXT, ARCHITECTURE AND COMMON RULES

```text
This document specifies the remaining bricks in the Premium Matrimony /
Marriage Bureau platform:

09.Chat 10.Tenant 11.Branch 12.Matchmaker 13.Crm 14.Subscription
15.Payment 16.Verification 17.PrivacySafety 18.Notification 19.Admin
20.Reporting

It complements modules 01.Identity, 02.Member, 03.Profile,
04.Preferences, 05.Search, 06.Matching, 07.Interest and 08.Shortlist.

TARGET STACK - Backend: .NET 8 ASP.NET Core Web API, Clean Architecture,
EF Core. - Database: PostgreSQL recommended for the initial modular
monolith. - Frontend: React, TypeScript, React Query. - Real-time:
SignalR for Chat where justified. - Background work: durable job
queue/workers. - Integration: versioned events, transactional
outbox/inbox, idempotent consumers. - Files: private object storage,
malware scanning, short-lived signed URLs. - Cache: optional Redis for
distributed cache, presence, rate limits and ephemeral state. -
Deployment: modular monolith initially. Module boundaries do not require
separate microservices.

NON-NEGOTIABLE ARCHITECTURE RULES 1. Each brick owns its domain
entities, tables, rules, APIs and lifecycle. 2. A brick must never
directly write another brick’s tables. 3. Cross-brick operations use
application contracts or versioned integration events. 4. Persist
business state and outbox event atomically. 5. Consumers use
inbox/deduplication and idempotent processing. 6. Tenant and branch
context is validated server-side; never trust a browser-supplied
TenantId. 7. Authorization is enforced on every server operation and
resource, not only by hiding UI controls. 8. Apply field-level privacy
and resource ownership checks in addition to role permissions. 9. Use
UTC for stored timestamps; preserve timezone identifiers for schedules
and local business rules. 10. Use UUID identifiers, optimistic
concurrency, structured errors, correlation IDs and audit history. 11.
Store money as integer minor units plus ISO currency; never use floating
point for monetary arithmetic. 12. Do not put secrets, passwords,
payment credentials, government ID values, private notes, message bodies
or raw documents in logs/events. 13. Published plans, policy/config
versions, templates and report metric definitions are immutable. Changes
create a new version. 14. Use pagination, server-side filtering, bounded
queries, rate limits and explicit request-size limits. 15. The platform
security/privacy baseline cannot be weakened by tenant or branch
configuration.

COMMON AUDIT FIELDS Id, CreatedAtUtc, CreatedByUserId, UpdatedAtUtc,
UpdatedByUserId, RowVersion. For history: ActorUserId,
RepresentedMemberId where relevant, Action, ReasonCode, OccurredAtUtc,
CorrelationId.

COMMON EVENT ENVELOPE EventId, EventType, SchemaVersion, OccurredAtUtc,
TenantId when applicable, CorrelationId, CausationId, minimal payload.
Events must be versioned, idempotent, privacy-minimized and replay-safe.
```

## CROSS-MODULE CONTRACTS, DEPENDENCIES AND DELIVERY PLAN

```text
A. AUTHORITY MATRIX

Identity: authentication, credentials, sessions and user identity.
Member: membership lifecycle and user/member relationships. Profile:
matrimonial biodata and profile publication. Preferences: desired
partner criteria. Search: candidate discovery execution. Matching:
compatibility scoring/evaluation. Interest: formal expression and
response lifecycle. Shortlist: private saved candidate collections.
Chat: authorized conversations and messages. Tenant: organization
boundary and lifecycle. Branch: operational unit and member/staff
assignments. Matchmaker: assisted matchmaking
assignments/tasks/recommendations. CRM: leads, opportunities, campaigns
and customer cases. Subscription: plans, subscriptions and entitlements.
Payment: gateway transactions, refunds and invoices. Verification:
evidence-based verification cases/results. PrivacySafety: consent,
privacy decisions, blocks, reports and restrictions. Notification:
delivery. Admin: control plane and approvals. Reporting: read-only
analytics.

B. CRITICAL CROSS-MODULE RULES

1.  Chat must not infer permission from a shortlist.
2.  Shortlist must not send Interest.
3.  Interest acceptance must not reveal private contact details by
    default.
4.  Matching must not bypass Preferences or PrivacySafety.
5.  Matchmaker cannot exceed explicit delegated actions.
6.  Tenant/Branch cannot weaken platform privacy/security.
7.  Subscription determines entitlement; feature modules enforce it.
8.  Payment confirms money movement; Subscription determines access
    consequence.
9.  Verification describes only the evidence and attribute checked.
10. Notification does not decide whether business event is valid.
11. Admin does not directly mutate another module’s tables.
12. Reporting is never the operational source of truth.
13. PrivacySafety restrictions override ordinary
    discovery/communication.
14. CRM conversion is idempotent and never silently fabricates Profile
    facts.
15. All integrations are tenant-aware, permission-aware, versioned and
    auditable.

C. RECOMMENDED EVENT CATALOGUE

Tenant: TenantCreated, TenantActivated, TenantSuspended, TenantClosed.

Branch: BranchCreated, BranchActivated, BranchClosed,
MemberBranchTransferred.

Matchmaker: MatchmakerAssigned, MatchmakerAssignmentRevoked,
DelegationGranted, DelegationRevoked, MatchmakerTaskCompleted.

CRM: LeadCreated, LeadQualified, LeadConverted, OpportunityWon,
OpportunityLost, CustomerCaseOpened, CustomerCaseResolved.

Subscription: SubscriptionCreated, SubscriptionActivated,
SubscriptionRenewed, SubscriptionPastDue, SubscriptionCancelled,
SubscriptionExpired, EntitlementChanged, UsageLimitReached.

Payment: PaymentOrderCreated, PaymentSucceeded, PaymentFailed,
RefundSucceeded, RefundFailed, InvoiceIssued.

Verification: VerificationRequested, VerificationSubmitted,
VerificationApproved, VerificationRejected, VerificationExpired,
VerificationAppealed.

PrivacySafety: ConsentGranted, ConsentWithdrawn, MemberBlocked,
MemberUnblocked, SafetyRestrictionApplied, SafetyRestrictionRemoved,
DataSubjectRequestCreated, DataSubjectRequestCompleted.

Notification: NotificationCreated, NotificationSubmitted,
NotificationDelivered, NotificationFailed, NotificationSuppressed.

Admin: RoleAssignmentChanged, ConfigurationPublished,
FeatureFlagChanged, SupportAccessGranted, SupportAccessRevoked.

Reporting: ProjectionUpdated, ProjectionFailed,
ReportExecutionCompleted, ReportExportCreated.

D. CROSS-CUTTING SECURITY CHECKLIST

-   Authentication on all non-public APIs.
-   Server-side authorization on every operation.
-   Resource ownership, tenant and branch checks.
-   Delegation/assignment checks.
-   Field-level privacy.
-   Encryption in transit and at rest.
-   Secrets in a secret manager.
-   Rate limits and abuse controls.
-   Input validation and output encoding.
-   CSRF protection where cookie auth is used.
-   CORS allowlist and secure headers.
-   Private object storage and short-lived signed URLs.
-   Audit high-risk actions.
-   No sensitive data in application logs.
-   Dependency/container scanning.
-   IDOR, privilege escalation, tenant escape, replay and concurrency
    tests.
-   Incident response, backup and restore tests.

E. GLOBAL NON-FUNCTIONAL TARGETS

These are initial engineering targets to validate under realistic
load: - Standard read API P95: 300–500 ms depending on operation. -
Standard write API P95: under 500 ms excluding external providers. -
Long-running work is asynchronous with status/correlation. - Core
member-facing availability target: 99.9% monthly. - Short transactions,
bounded queries and pagination. - Per-module SLOs, error budgets and
alerts agreed before production. - Load-test peak users, tenant/branch
volume and background jobs. - Test backup restore and disaster
recovery. - Monitor outbox lag, dead-letter count, job depth, database
saturation and provider health.

F. GLOBAL DEFINITION OF DONE

A brick is not complete merely because CRUD screens work. It is complete
when: - Domain ownership and boundaries documented. - Entities,
constraints and indexes implemented. - Lifecycle transitions validated
and tested. - API contracts and stable error codes documented. - Server
authorization enforced. - Tenant/branch isolation tests pass. -
Field-level privacy enforced. - Cross-module contracts/events
versioned. - Outbox/inbox and idempotency implemented where
applicable. - Concurrency and retry behaviour tested. - Audit and
observability implemented. - UI covers loading, empty, error,
unavailable and denied states. - Accessibility/responsive behaviour
verified. - Performance and security tests pass. - Operational runbooks
and recovery procedures exist. - Product owner accepts workflows and
acceptance criteria.

G. OPEN DECISIONS REQUIRED BEFORE PRODUCTION

These decisions depend on business model, jurisdiction, legal review,
gateway/provider contracts and expected scale. Recommendations here are
starting assumptions, not legal advice or final commercial policy.

1.  Tenant/member relationship: Can one member belong to multiple
    tenants? Is Member globally unique? Can a member transfer between
    tenants? Recommended: global Member identity plus explicit tenant
    servicing relationships; never silently duplicate a person.

2.  Delegated family/matchmaker authority: Which actions can
    parents/guardians perform? Can matchmaker send Interest or
    participate in Chat? Recommended: explicit action-level delegation
    with expiry and revocation.

3.  Chat prerequisite: Is accepted InterestConnection required? Can paid
    conversations be initiated? Can matchmaker participate? Recommended:
    accepted InterestConnection as default; no contact disclosure solely
    from acceptance.

4.  Verification: Which documents are necessary? Which
    providers/jurisdictions? Is biometric verification justified?
    Recommended: begin with email/phone and proportionate manual checks;
    defer biometric workflows pending specialist/legal review.

5.  Subscription/payment: Recurring vs fixed-term products, gateway, tax
    inclusion, refund/cancellation rules and invoice requirements.
    Recommended: immutable plan versions and price/tax snapshots;
    confirm local accounting/legal rules.

6.  Privacy/retention: Retention by category, legal hold,
    deletion/anonymization, residency and cross-border processing.
    Recommended: complete data inventory and legal/privacy review before
    production.

7.  CRM: Which channels are used? What consent evidence is required?
    Recommended: separate prospect lifecycle from Member lifecycle and
    recheck consent immediately before send.

8.  Reporting: Who may see revenue, member-level and safety reports?
    What is authoritative revenue? What cohort size is safe?
    Recommended: publish metric dictionary and access matrix before
    dashboards.

H. IMPLEMENTATION SEQUENCING

Recommended technical order: 1. Establish shared authorization, audit,
tenant context, event infrastructure and data-access conventions. 2.
Implement Tenant and Branch foundations. 3. Implement PrivacySafety
consent/block/policy contracts early; dependent modules must integrate
with them. 4. Implement Subscription and Payment commercial foundation.
5. Implement Notification infrastructure. 6. Implement Verification. 7.
Implement Matchmaker and CRM operational workflows. 8. Implement Chat
after Interest, PrivacySafety and authorization contracts are stable. 9.
Build Admin control plane progressively to manage the capabilities
above. 10. Build Reporting projections progressively from versioned
events; do not wait until all modules are complete.

FINAL IMPLEMENTATION NOTE

This is a requirements baseline for design, estimation and Jira
decomposition. Before production, confirm the open decisions, create
module-specific API/event schemas, finalize permission matrices, approve
retention and commercial/legal policies, define operational SLOs and
convert the stories into Jira issues with testable acceptance criteria.
```

