# 17. PRIVACYSAFETY

Source: "Start Project System Requirements Baseline — Modules 09 to 20", version 1.0, 05 December 2026. Read [00-platform-baseline.md](00-platform-baseline.md) first for the common rules and the project adaptations.

```text
17.1 PURPOSE

PrivacySafety is the central authority for privacy preferences, consent
records, blocks, discoverability decisions, safety reports, moderation
cases, restrictions, data-subject requests and privacy incidents. Other
modules call policy contracts and consume events; they must not create
competing block/consent logic.

It does not replace authentication or module-level authorization. It
does not guarantee legal compliance without jurisdiction-specific
review.

17.2 PRINCIPLES

-   Purpose limitation and data minimization.
-   Explicit, granular consent where required.
-   Consent by purpose/channel/version.
-   Consent withdrawal propagates to relevant modules.
-   Blocks and safety restrictions override ordinary
    discovery/communication.
-   Do not expose blocker/reporter identity where unsafe.
-   Sensitive data is not inferred for matching, targeting or analytics.
-   Retention is purpose-specific.
-   Sensitive access and overrides are audited.
-   Platform privacy/security minimums cannot be weakened by tenant.

17.3 ENTITIES

ConsentPurpose: Code, Name, Description, Category (ESSENTIAL,
PROFILE_VISIBILITY, MARKETING, COMMUNICATION, VERIFICATION, ANALYTICS,
THIRD_PARTY_SHARING), Required/Optional, ConsentTextVersion,
AllowedChannels, Effective dates.

ConsentRecord: Id, SubjectType, SubjectId, PurposeCode, Channel, Status
(GRANTED, DENIED, WITHDRAWN, EXPIRED), CapturedAtUtc, CapturedByUserId,
Source, ConsentTextVersion, EvidenceReference, ExpiresAtUtc,
WithdrawnAtUtc, TenantId.

PrivacyPreference: SubjectMemberId, ProfileDiscoverability
(PUBLIC_TO_ELIGIBLE, MEMBERS_ONLY, MATCHES_ONLY, HIDDEN),
PhotoVisibility, ContactVisibility, OnlineStatusVisibility,
LastSeenVisibility, approved audience restrictions, Version,
UpdatedAtUtc.

FieldAccessPolicy: FieldCode, Classification (PUBLIC, MEMBER_PRIVATE,
SENSITIVE, HIGHLY_RESTRICTED), AllowedAudience, Purpose, Context,
DefaultVisibility, TenantOverrideAllowed, PolicyVersion.

BlockRelationship: Id, BlockerMemberId, BlockedMemberId, Status (ACTIVE,
REVOKED), CreatedAtUtc, RevokedAtUtc, private ReasonCode. Directional
record; enforcement policy prevents prohibited interaction in the
required direction(s).

SafetyReport: Id, ReporterMemberId/UserId, ReportedMemberId/UserId,
ReportType, RelatedModule, RelatedResourceId, Description,
EvidenceReferences, Status (SUBMITTED, TRIAGED, INVESTIGATING, ACTIONED,
DISMISSED, APPEALED), Severity, AssignedModeratorId, timestamps.

ModerationCase: Id, SourceReportId, SubjectReference, CaseType,
Severity, Status, AssignedTeam/User, restricted notes, ActionTaken,
ResolutionCode, timestamps.

SafetyRestriction: Id, SubjectType, SubjectId, RestrictionType
(DISCOVERY_LIMIT, INTEREST_LIMIT, CHAT_SUSPEND, PROFILE_HIDE,
ACCOUNT_REVIEW, TEMPORARY_SUSPENSION, PERMANENT_RESTRICTION), Scope,
ReasonCode, StartAtUtc, EndAtUtc, Status, IssuedBy, ReviewedAtUtc,
AppealReference.

DataSubjectRequest: Id, SubjectMemberId/UserId, RequestType (ACCESS,
CORRECTION, EXPORT, ERASURE, RESTRICTION, CONSENT_WITHDRAWAL), Status
(RECEIVED, IDENTITY_CHECK, REVIEW, IN_PROGRESS, COMPLETED, REJECTED,
CANCELLED), RequestedAtUtc, DueAtUtc, CompletedAtUtc,
VerificationReference, DecisionReason.

RetentionPolicy: DataCategory, Purpose, RetentionPeriod, LegalHoldRule,
DeletionMethod, PolicyVersion.

PrivacyIncident: IncidentNumber, Type, Severity, DetectedAtUtc,
AffectedResourceReferences, ContainmentStatus, Investigation,
NotificationDecision, Resolution.

PrivacyAudit: Actor, subject, action, purpose, resource, result,
timestamp, correlation; do not copy sensitive values.

17.4 POLICY DECISION SERVICE

Inputs: actor user/member, represented member, subject member, resource
type/id, action, purpose, tenant/branch, context
(search/profile/interest/chat/export), requested field codes.

Response: ALLOW/DENY/REQUIRES_REVIEW, permitted fields/masked
representation, safe reason code, policy version, obligations (audit,
watermark, consent prompt, rate limit), timestamp and correlation.

High-risk operations fail closed if policy service unavailable. Cache
decisions only with bounded TTL and invalidation. Callers still enforce
their own resource ownership. Do not expose internal moderation reasons
to ordinary users.

17.5 BLOCK WORKFLOW

-   Member blocks another from profile/search/interest/chat surfaces.
-   Create block idempotently.
-   Invalidate caches and publish MemberBlocked.
-   Search excludes prohibited pair.
-   Interest prevents new requests and applies policy to pending/active
    connections.
-   Chat prevents messages and applies existing conversation policy.
-   Matchmaker cannot override.
-   Shortlist hides restricted details and can show generic unavailable
    state.
-   Notification must not reveal block event to blocked party.
-   Unblock requires blocker action or authorized safety process;
    preserve audit.

17.6 REPORT/MODERATION

-   Report member/profile/message/image/document/behaviour.
-   Reason category and optional description/evidence.
-   Reporter must not be forced to contact reported person.
-   Triage severity; assign authorized moderator.
-   Actions may include warning, content removal, profile hide,
    communication restriction, temporary/permanent suspension or
    specialist escalation.
-   High-impact action requires appropriate review/approval.
-   Do not permanently sanction solely on unreviewed low-confidence
    signal.
-   Provide appeal/independent review.
-   Restrict evidence access and audit every view.
-   Do not reveal reporter identity unless legally required and
    approved.

17.7 CONSENT AND DATA RIGHTS

-   Consent is purpose/channel/version specific.
-   Capture who, when, how and wording version.
-   Withdrawal stops future optional processing subject to lawful
    retention.
-   Do not bundle unrelated optional purposes.
-   Marketing consent is channel-specific.
-   Tenant cannot rewrite platform consent wording.
-   Data subject requests orchestrate Member, Profile, Identity, Chat,
    Payment, Verification, CRM, Reporting and storage.
-   Verify requester proportionately.
-   Distinguish deletion from legal retention, safety evidence,
    financial record obligations and anonymization.
-   Do not mark request complete until required modules acknowledge
    completion.
-   Include downstream processors where required.

17.8 PRIVACY-BY-DESIGN

-   Field classification and masking.
-   Encrypt highly restricted identifiers/evidence.
-   Strip GPS/EXIF from public derivatives.
-   No public storage keys.
-   No private notes/messages for unrelated analytics or AI training.
-   Do not infer sensitive traits (religion, caste, health, sexuality,
    political beliefs, etc.).
-   Define residency/cross-border transfer with legal review.
-   Maintain incident response and breach procedures.
-   Small-cohort reporting safeguards.

17.9 APIS

Base: /api/v1/privacy-safety GET/PUT /preferences GET /consents; POST
/consents; POST /consents/{id}/withdraw POST /blocks; GET /blocks;
DELETE /blocks/{id} POST /reports; GET /reports/{id} POST
/data-subject-requests; GET /data-subject-requests Internal-only policy
decision contract GET /admin/moderation/queue; GET
/admin/moderation/{id} POST /admin/moderation/{id}/assign; /actions;
/appeal-decision GET /admin/retention-policies POST
/admin/privacy-incidents GET /admin/audit

17.10 PERMISSIONS

PRIVACY.PREFERENCES.VIEW, PRIVACY.PREFERENCES.UPDATE,
PRIVACY.CONSENT.VIEW, PRIVACY.CONSENT.GRANT, PRIVACY.CONSENT.WITHDRAW,
PRIVACY.BLOCK.CREATE, PRIVACY.BLOCK.VIEW.OWN, PRIVACY.BLOCK.REVOKE,
SAFETY.REPORT.CREATE, SAFETY.REPORT.VIEW.OWN, SAFETY.MODERATION.VIEW,
SAFETY.MODERATION.ASSIGN, SAFETY.MODERATION.ACTION,
SAFETY.MODERATION.APPEAL.REVIEW, PRIVACY.DATA_REQUEST.CREATE,
PRIVACY.DATA_REQUEST.VIEW.OWN, PRIVACY.DATA_REQUEST.PROCESS,
PRIVACY.POLICY.MANAGE, PRIVACY.RETENTION.MANAGE,
PRIVACY.INCIDENT.MANAGE, PRIVACY.AUDIT.VIEW.

17.11 ACCEPTANCE/JIRA

PS-001 privacy preferences update. PS-002 consent captures
purpose/version. PS-003 withdrawal propagates. PS-004 block prevents
prohibited discovery/communication. PS-005 caches invalidated. PS-006
blocker identity hidden. PS-007 matchmaker cannot override. PS-008
hidden profiles/facets do not leak. PS-009 report without contacting
reported member. PS-010 evidence access audited. PS-011 moderator
authorization enforced. PS-012 high-impact sanction approval. PS-013
appeal supported. PS-014 data request tracked cross-module. PS-015 not
complete before acknowledgements. PS-016 legal hold supported. PS-017
field decisions enforced by callers. PS-018 high-risk fail-closed.
PS-019 audit minimizes sensitive data. PS-020 tenant cannot weaken
platform policy. PS-021 export excludes unauthorized third-party data.
PS-022 deletion follows retention exceptions. PS-023 incident records
containment. PS-024 tenant isolation.

Stories: PS-01 consent catalogue/version; PS-02 capture/withdraw; PS-03
privacy preferences; PS-04 field policies; PS-05 decision service; PS-06
block; PS-07 integrations; PS-08 reporting; PS-09 moderation; PS-10
restriction/appeal; PS-11 data request orchestration; PS-12 retention;
PS-13 audit; PS-14 incidents; PS-15 member privacy centre; PS-16
moderator console; PS-17 security tests.
```

## Project additions: cycle 1 (2026-12-12)

Added by lifecycle step 3 for cycle 1 ([cycle-1.md](../process/cycles/cycle-1.md)). Stories are in `jira/plan/backlog/13-privacy-safety.json`. PS-15 (member privacy centre) is split: part 1 (visibility, blocks, consents) is in cycle 1.

| Rule code | Rule | Story |
|-----------|------|-------|
| `privacy_safety.member_owns_preferences` | Only the member changes their privacy preferences from the Public Portal. | PS-15 |
| `privacy_safety.block_names_for_blocker` | The block list shows the blocked member's display name to the blocker only (`IUserDisplayNameReader`). | PS-15 |
| `privacy_safety.labels` | Discoverability: PublicToEligible "Everyone eligible", MembersOnly "Signed-in members", MatchesOnly "Only my matches", Hidden "Hidden from search and matches". | PS-15 |
| `privacy_safety.server_enforced` | The privacy centre is a view; every rule is enforced on the server. | PS-15 |
| `privacy_safety.activity_follows_last_seen` | The "recently active" band follows `LastSeenVisibility`, shared through `IActivityVisibilityReader`. | PS-18 |
| `privacy_safety.activity_default` | Without a stored preference the audience is Connections (owner decision R-18). | PS-18 |
| `privacy_safety.event_ids_only` | `PrivacyPreferencesChanged` carries the subject id and version only. | PS-18 |
