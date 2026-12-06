# PrivacySafety brick: gaps

This file compares "17. PrivacySafety" ([docs/specs/17-privacy-safety.md](../specs/17-privacy-safety.md), with the common rules in [00-platform-baseline.md](../specs/00-platform-baseline.md)) and the brick's [REQUIREMENTS.md](../../src/Bricks/17.PrivacySafety/REQUIREMENTS.md) with the code in `src/Bricks/17.PrivacySafety`. The spec's stories are PS-01 to PS-17 and its acceptance criteria PS-001 to PS-024.

Last reviewed: 2026-12-06. Overall coverage: about 55 % (backend of PS-01, PS-02, PS-03, PS-05, PS-06, PS-08, PS-09, PS-10, PS-13 built; consumers in other bricks, retention, incidents, field policies and all UI open).

## Decisions taken

| # | Decision | What the code does |
|---|----------|--------------------|
| 1 | Routes | Endpoints live under `/api/privacy-safety` (no `/api/v1`). Member routes use the caller from the token; staff routes are under `/admin/*` or `/members/{memberUserId}/*`. |
| 2 | Stack | .NET 10, SQL Server schema `privacy` (CLAUDE.md wins). |
| 3 | Error codes | `BusinessRuleException` with `privacy_safety.<reason>` (`not_found`, `forbidden`, `conflict`, `invalid_transition`, `invalid_block`, `channel_not_allowed`, `consent_required`, `second_reviewer_required`, ...). Enum values use the shared `validation.invalid_value`. |
| 4 | Identity of subjects | Every record is keyed by user id (the shared key between bricks), not member id. |
| 5 | Policy contract | `SharedKernel/Safety/IPrivacyPolicyDecider` (`DecideAsync`, `ListWithheldSubjectsAsync`) is implemented by `PrivacyPolicyDecider`; callers use `DecideOrDenyAsync`, which fails closed. `IMemberBlockReader` stays for existing consumers. |
| 6 | Consent location | PrivacySafety now owns consent purposes, wording versions and records (`IConsentReader`). Member's `MemberConsent` and `IMemberConsentReader` (used by Onboarding) still exist; migrating them is open (P0). |
| 7 | Member permissions | Member-facing routes use `SignedIn` (like the rest of the platform); the member self permissions are still seeded on the `MEMBER` role. Staff routes use `PRIVACY.*` / `SAFETY.*` permissions. |
| 8 | Tenant scope | Moderation queue, cases, restrictions and data-subject requests are scoped through `ModerationScope`: platform staff see everything, tenant staff only subjects whose primary tenant (`IMemberPlacementReader`) is theirs. |

## What exists today

| Area | Evidence |
|------|----------|
| Model | Domain entities `MemberBlock` (Active/Revoked, reason code), `ConsentPurpose`, `ConsentText`, `ConsentRecord`, `PrivacyPreference`, `SafetyReport`, `ModerationCase`, `SafetyRestriction` (approval, appeal), `DataSubjectRequest`, `PrivacyAuditEntry`, `PrivacySafetyOutboxMessage`; rules in `Domain/Rules`. Tables in migration `AddPrivacySafetyAuthority` (the old `AbuseReport` stub was dropped). |
| Consent catalogue | Seeded purposes `TERMS`, `PRIVACY_NOTICE` (required), `PROFILE_VISIBILITY`, `MARKETING_EMAIL/SMS/WHATSAPP`, `VERIFICATION_CHECKS` (365 days), `PRODUCT_ANALYTICS`, each with version-1 wording (`Infrastructure/Persistence/Seeds`). |
| Blocks (PS-06) | `BlockRecorder`: idempotent block, reinstate, revoke by the blocker or by staff (`POST /admin/blocks/revoke`, reason required); `MemberBlocked` / `MemberUnblocked` outbox events and audit. |
| Consents (PS-01, PS-02) | `GET /consents/purposes`, `GET/POST /consents`, `POST /consents/{id}/withdraw`; staff `GET/POST /members/{memberUserId}/consents`; `POST /admin/consents/purposes/{code}/texts` publishes a new wording version. Channel, required-purpose and expiry rules; `ConsentGranted` / `ConsentWithdrawn` events. |
| Privacy preferences (PS-03) | `GET/PUT /preferences` (discoverability, photo, contact, online status, last seen; versioned). |
| Policy decisions (PS-05) | `PrivacyPolicyDecider`: self → allow; block either way → deny with neutral `privacy_safety.unavailable`; actor restrictions per action; withdrawn subject → deny; account review → `RequiresReview` with `manual_review` obligation; hidden / matches-only discoverability. `ListWithheldSubjectsAsync` returns blocked, withheld and hidden users for an action. Staff check: `GET /admin/decisions`. |
| Reports and moderation (PS-08, PS-09) | `POST/GET /reports`, `GET /reports/{id}` (own only, reported member is never notified); reports are triaged by type and grouped into one open case per subject and type. `/admin/moderation/queue`, `/{id}` (every evidence view audited), `/assign`, `/notes`, `/actions`. |
| Restrictions and appeals (PS-10) | Actions map to restrictions; suspensions and permanent restrictions wait for a second moderator (`/admin/restrictions/{id}/review`). `/lift`, member `GET /restrictions` and `POST /restrictions/{id}/appeal`, independent `appeal-decision`. Hourly expiry job; `SafetyRestrictionApplied` / `Removed` events. |
| Data-subject requests (PS-11, partial) | `POST/GET /data-subject-requests`, `/{id}/cancel`; staff `GET /admin/data-subject-requests`, `POST /{id}/status` (lifecycle, reason on rejection, verification reference); `DataSubjectRequestCreated` / `Completed` events. |
| Audit (PS-13) | `PrivacyAuditEntry` for every change and evidence view, stores codes and ids only; `GET /admin/audit`. |
| Outbox | `PrivacySafetyOutboxDispatcher` → `IPrivacySafetyEventSubscriber`s, enqueued after each commit plus an hourly sweep (`PrivacySafetySchedule`). |
| Permissions | 21 `PRIVACY.*` / `SAFETY.*` codes seeded in Identity (`AddPrivacySafetyPermissions`); moderation to tenant and branch admins, appeal review and data-request processing to tenant admins, consent view/grant to branch staff, self permissions to members. |
| MCP | `privacy_safety_list_consent_purposes`, `_list_moderation_queue`, `_list_restrictions`, `_decide`, `_calculate_statistics` (read-only). |
| Tests | `tests/Matrimony.PrivacySafety.Tests` (37): blocks, consent, decision rules, restrictions and appeals, moderation, data-subject requests. |

## Acceptance criteria

| ID | Status | Evidence or gap |
|----|--------|-----------------|
| PS-001 privacy preferences update | Done | `PUT /preferences`, versioned and audited. |
| PS-002 consent captures purpose/version | Done | `ConsentRecord` stores purpose code, text version, channel, actor, evidence. |
| PS-003 withdrawal propagates | Partial | `ConsentWithdrawn` event published; no subscriber yet (Notification/CRM). |
| PS-004 block prevents discovery/communication | Partial | Decider denies; Search, Interest and Shortlist honour blocks. Matching, Chat and Profile `/view` do not call the decider yet. |
| PS-005 caches invalidated | Partial | Block events exist; Matching's precomputed recommendations do not subscribe yet. |
| PS-006 blocker identity hidden | Done | Neutral reason code; block list shows only the caller's own blocks. |
| PS-007 matchmaker cannot override | Missing | Matching inclusion overrides do not consult the decider. |
| PS-008 hidden profiles/facets do not leak | Partial | `ListWithheldSubjectsAsync` exists; Search does not use it for discoverability or facets yet. |
| PS-009 report without contacting reported member | Done | No event or notification about the report. |
| PS-010 evidence access audited | Done | `moderation.evidence.view` audit on every case open. |
| PS-011 moderator authorization enforced | Done | `SAFETY.MODERATION.*` policies plus tenant scope. |
| PS-012 high-impact sanction approval | Done | Second moderator required; permanent restriction needs high severity. |
| PS-013 appeal supported | Done | One appeal per restriction, decided by someone other than the issuer. |
| PS-014 data request tracked cross-module | Partial | Requests tracked here; no per-module task list. |
| PS-015 not complete before acknowledgements | Missing | No module acknowledgement model. |
| PS-016 legal hold supported | Missing | |
| PS-017 field decisions enforced by callers | Missing | Decisions cover actions, not field masking; no `FieldAccessPolicy`. |
| PS-018 high-risk fail-closed | Done (contract) | `DecideOrDenyAsync` denies on any failure; callers still need to adopt it. |
| PS-019 audit minimizes sensitive data | Done | Audit stores codes, ids and status only; no notes, descriptions or values. |
| PS-020 tenant cannot weaken platform policy | Missing | No tenant-level privacy configuration exists yet. |
| PS-021 export excludes third-party data | Missing | No export job. |
| PS-022 deletion follows retention exceptions | Missing | No `RetentionPolicy`. |
| PS-023 incident records containment | Missing | No `PrivacyIncident`. |
| PS-024 tenant isolation | Partial | Staff queues scoped by subject tenant; entities are not `ITenantScoped`. |

## Gaps

### P0: consumers and authority

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|--------------------|
| Matching | Missing | Exclude `ListWithheldSubjectsAsync(..., Discover)` from recommendations, reject overrides on blocked pairs, subscribe to `MemberBlocked` and `SafetyRestrictionApplied` to invalidate stored results. | PS-07, PS-004, PS-005, PS-007 |
| Profile view and Search | Missing | Profile `/view` must call `IsAllowedAsync(..., ViewProfile)`; Search must drop withheld subjects (discoverability, restrictions) from results and facets. | PS-05, PS-004, PS-008 |
| Interest and Chat | Partial | Interest should use the decider for `interest.send` (restrictions) and subscribe to `MemberBlocked` instead of lazy enforcement; Chat (not built) must check `chat.send`. | PS-07 |
| Member suspension | Missing | `TemporarySuspension` / `PermanentRestriction` should suspend the account (Member and Identity sessions) through an event subscriber. | PS-10 |
| Consent migration | Missing | Move Member's `MemberConsent` rows into `ConsentRecord`, serve Onboarding from `IConsentReader`, retire `/api/members/{memberId}/consents`. | PS-01, PS-02 |

### P1: member privacy centre and consoles

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|--------------------|
| api-client | Missing | `privacySafetyApi`, `privacySafetyKeys` and types for the routes above. | PS-15 |
| Member privacy centre | Missing | Public Portal: privacy settings, consents, block list, report and block actions on profile, match and interest cards, my restrictions and appeal, data requests. | PS-15 |
| Moderator console | Missing | Data Entry Portal: queue, case view, notes, actions, pending approvals, appeals, data requests. Metadata Portal: consent wording, audit. | PS-16 |
| Field access policies | Missing | `FieldAccessPolicy` with classification and audience, Platform → Tenant narrowing, field masking in decisions; reconcile with Profile `MediaVisibility`. | PS-04, PS-017, PS-020 |
| Report evidence upload | Missing | Evidence references are free text; upload through `IFileStorage` with scanning and signed download. | PS-08 |

### P2: data rights, retention, incidents and hardening

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|--------------------|
| Data-subject orchestration | Partial | Per-module tasks and acknowledgements, export package, erasure hand-off to Member's `MemberDeletionRequest`. | PS-11, PS-014, PS-015, PS-021 |
| Retention and legal hold | Missing | `RetentionPolicy`, legal hold, `/admin/retention-policies`. | PS-12, PS-016, PS-022 |
| Incidents | Missing | `PrivacyIncident`, `/admin/privacy-incidents`. | PS-14, PS-023 |
| Privacy-by-design | Missing | Encryption of restricted identifiers, EXIF stripping (Profile), small-cohort safeguards (Reporting). | PS-04, PS-12 |
| Security tests | Partial | Domain unit tests only; no API-level authorization, tenant-escape or leakage tests. | PS-17 |

## Dependencies on other bricks

| Brick | Needs |
|-------|-------|
| Member | Consent migration; apply suspension restrictions; deletion hand-off. |
| Profile | Decider check on `/view`; field policies in the projection; EXIF stripping. |
| Search | Use withheld subjects for results and facets. |
| Matching | Exclude withheld subjects, reject overrides on blocked pairs, subscribe to events. |
| Interest | Decider for `interest.send`, subscribe to `MemberBlocked`. |
| Chat | Decider for `chat.send` and attachment download. |
| Notification | Subscribe to consent withdrawal; never notify the blocked or reported party. |
| Reporting | Small-cohort safeguards on safety reports. |
