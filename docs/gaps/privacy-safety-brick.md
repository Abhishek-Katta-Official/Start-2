# PrivacySafety brick: gaps

This file compares "17. PrivacySafety" ([docs/specs/17-privacy-safety.md](../specs/17-privacy-safety.md), with the common rules in [00-platform-baseline.md](../specs/00-platform-baseline.md)) and the brick's [REQUIREMENTS.md](../../src/Bricks/17.PrivacySafety/REQUIREMENTS.md) with the code in `src/Bricks/17.PrivacySafety`. The spec's stories are PS-01 to PS-17 and its acceptance criteria PS-001 to PS-024.

Last reviewed: 2026-12-12. Overall coverage: about 62 % (backend of PS-01, PS-02, PS-03, PS-05, PS-06, PS-07, PS-08, PS-09, PS-10, PS-13 built; Matching, Profile, Search and Interest use the decision service; consent migration, retention, incidents, field policies and all UI open).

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
| 9 | Activity reader location (PS-18) | The story asks to register `ActivityVisibilityReader` in `PrivacySafetyInfrastructureRegistration`. Like the other SharedKernel readers (`MemberBlockReader`, `ConsentReader`) it lives in `BusinessLogicServices/Services` and is registered in `PrivacySafetyBusinessLogicRegistration`; it reads through `IPrivacyPreferenceRepository.ListLastSeenVisibilitiesAsync`, which batches ids in chunks of 500 to stay under SQL Server's parameter limit. |
| 10 | Preferences-changed payload (PS-18) | `PrivacyPreferencesChanged` uses the existing outbox columns: `SubjectUserId` is the member and `Code` is the new version number. No preference values are published. Every save raises it, even when the values did not change, because every save bumps the version. |
| 11 | Concurrent privacy saves (PS-15) | `PUT /preferences` requires `expectedVersion` (review item 5 of 2026-12-13): a missing value is refused as 400 `privacy_safety.expected_version_required`; the Public Portal, the api-client type (`expectedVersion: number`) and the demo seeds already send it. A stale value is refused as 409 `privacy_safety.conflict` (`PrivacyPreferenceRules.EnsureExpectedVersion`), and `PrivacyPreference.Version` is now an EF concurrency token, so two saves that read the same version can't both win (the unit of work turns the concurrency failure into the same conflict). Migration `MakePrivacyPreferenceVersionConcurrent` changes only the model snapshot (no schema change). Callers that omit the version keep the old last-write-wins behaviour. |
| 12 | Consent withdrawal errors (PS-15) | Withdrawing a consent that is not active (already withdrawn, expired or denied) now returns 409 `privacy_safety.invalid_transition` instead of 400 `privacy_safety.consent_not_active`, as PS-15 asks. Required purposes still return `privacy_safety.consent_required`, and the privacy centre hides Withdraw for them. |
| 13 | Blocked display names (PS-15, QA-20261213-4) | `MemberBlockResponse.BlockedDisplayName` (`BlockedMemberNamer`) prefers the profile display name ("First L.") from the existing `ISearchCandidateSource.FindAsync` (Profile), because OTP members have no Identity `DisplayName`. Only blocked members without a real profile name are looked up in `IUserDisplayNameReader` (Identity, ID-25), in one batched call; if neither has a name, "Member" is shown (`DisplayNameRules`). Only the blocker's own list carries names; no photo or contact is read. The profile lookup is one call per blocked member, because no batched profile-name contract exists yet. |
| 14 | Privacy centre UI (PS-15) | `ChoiceChips` title-cases its options, so the labels from rule `privacy_safety.labels` show as "Everyone Eligible", "Hidden From Search And Matches" and so on. The screen shows an "unsaved changes" notice instead of blocking navigation; a leave guard needs a navigation hook the shell does not offer yet. Loading states use the shared spinner, not skeletons. |
| 15 | Registration consents (QA-20261213-3) | Member's `MemberCreated` payload now carries the registration consents (`consent.<Type>` = `Granted`/`Denied`, `consentVersion`, `consentChannel`, `consentCapturedByUserId`). `PrivacySafetyMemberEventSubscriber` queues `RegistrationConsentImportRunner`, which records them as `ConsentRecord`s with evidence `member-registration`, the event time and the purpose's current wording version. Mapping (`RegistrationConsentRules`): Terms -> `TERMS`, Privacy -> `PRIVACY_NOTICE`, Marketing -> `MARKETING_EMAIL` only (the registration checkbox names no channel, so SMS and WhatsApp are not assumed); `DataProcessing` and `ServiceCommunication` have no purpose and are skipped. A purpose the member already decided in PrivacySafety is never overwritten, and an import that breaks a consent rule (refused required purpose, channel not allowed) is skipped instead of failing, so redelivery is harmless. |
| 16 | Registration consent backfill (QA-20261213-3) | `RegistrationConsentBackfill` runs once at every API start (`PrivacySafetySchedule`). It reads members through existing SharedKernel contracts only: profile owners (`ISearchCandidateSource.ListOwnerUserIdsAsync`) plus every member who has signed in since activity tracking began (`IMemberActivityReader`), skips subjects that already have an imported record, and copies the **granted** consents from `IMemberConsentReader` (evidence `member-registration-backfill`, channel Web, captured time = backfill time, because that contract gives only the consent types). No migration reads Member tables. |

## What exists today

| Area | Evidence |
|------|----------|
| Model | Domain entities `MemberBlock` (Active/Revoked, reason code), `ConsentPurpose`, `ConsentText`, `ConsentRecord`, `PrivacyPreference`, `SafetyReport`, `ModerationCase`, `SafetyRestriction` (approval, appeal), `DataSubjectRequest`, `PrivacyAuditEntry`, `PrivacySafetyOutboxMessage`; rules in `Domain/Rules`. Tables in migration `AddPrivacySafetyAuthority` (the old `AbuseReport` stub was dropped). |
| Consent catalogue | Seeded purposes `TERMS`, `PRIVACY_NOTICE` (required), `PROFILE_VISIBILITY`, `MARKETING_EMAIL/SMS/WHATSAPP`, `VERIFICATION_CHECKS` (365 days), `PRODUCT_ANALYTICS`, each with version-1 wording (`Infrastructure/Persistence/Seeds`). |
| Blocks (PS-06) | `BlockRecorder`: idempotent block, reinstate, revoke by the blocker or by staff (`POST /admin/blocks/revoke`, reason required); `MemberBlocked` / `MemberUnblocked` outbox events and audit. |
| Consents (PS-01, PS-02) | `GET /consents/purposes`, `GET/POST /consents`, `POST /consents/{id}/withdraw`; staff `GET/POST /members/{memberUserId}/consents`; `POST /admin/consents/purposes/{code}/texts` publishes a new wording version. Channel, required-purpose and expiry rules; `ConsentGranted` / `ConsentWithdrawn` events. |
| Privacy preferences (PS-03) | `GET/PUT /preferences` (discoverability, photo, contact, online status, last seen; versioned, optional `expectedVersion`, concurrency token). Every save writes `PrivacyPreferencesChanged`. `IActivityVisibilityReader` exposes the last-seen audience to Search (PS-18). |
| Member privacy centre (PS-15 part 1) | Public Portal `/privacy` (navigation item and a Privacy link on Profile): Visibility tab (five audience groups, save with version, saved / conflict / error notices), Blocked tab (display names, Unblock with confirmation), Consents tab (purpose names, status, Withdraw with confirmation for non-required purposes). api-client `privacySafetyApi`, `privacySafetyKeys` and types. |
| Policy decisions (PS-05) | `PrivacyPolicyDecider`: self → allow; block either way → deny with neutral `privacy_safety.unavailable`; actor restrictions per action; withdrawn subject → deny; account review → `RequiresReview` with `manual_review` obligation; hidden / matches-only discoverability. `ListWithheldSubjectsAsync` returns blocked, withheld and hidden users for an action. Staff check: `GET /admin/decisions`. |
| Reports and moderation (PS-08, PS-09) | `POST/GET /reports`, `GET /reports/{id}` (own only, reported member is never notified); reports are triaged by type and grouped into one open case per subject and type. `/admin/moderation/queue`, `/{id}` (every evidence view audited), `/assign`, `/notes`, `/actions`. |
| Restrictions and appeals (PS-10) | Actions map to restrictions; suspensions and permanent restrictions wait for a second moderator (`/admin/restrictions/{id}/review`). `/lift`, member `GET /restrictions` and `POST /restrictions/{id}/appeal`, independent `appeal-decision`. Hourly expiry job; `SafetyRestrictionApplied` / `Removed` events. |
| Data-subject requests (PS-11, partial) | `POST/GET /data-subject-requests`, `/{id}/cancel`; staff `GET /admin/data-subject-requests`, `POST /{id}/status` (lifecycle, reason on rejection, verification reference); `DataSubjectRequestCreated` / `Completed` events. |
| Audit (PS-13) | `PrivacyAuditEntry` for every change and evidence view, stores codes and ids only; `GET /admin/audit`. |
| Outbox | `PrivacySafetyOutboxDispatcher` → `IPrivacySafetyEventSubscriber`s, enqueued after each commit plus an hourly sweep (`PrivacySafetySchedule`). |
| Permissions | 21 `PRIVACY.*` / `SAFETY.*` codes seeded in Identity (`AddPrivacySafetyPermissions`); moderation to tenant and branch admins, appeal review and data-request processing to tenant admins, consent view/grant to branch staff, self permissions to members. |
| MCP | `privacy_safety_list_consent_purposes`, `_list_moderation_queue`, `_list_restrictions`, `_decide`, `_calculate_statistics` (read-only). |
| Tests | `tests/Matrimony.PrivacySafety.Tests` (74): blocks, consent, decision rules, restrictions and appeals, moderation, data-subject requests, activity audiences, the preferences-changed event, stale versions, blocked display names. |

## Acceptance criteria

| ID | Status | Evidence or gap |
|----|--------|-----------------|
| PS-001 privacy preferences update | Done | `PUT /preferences`, versioned and audited. |
| PS-002 consent captures purpose/version | Done | `ConsentRecord` stores purpose code, text version, channel, actor, evidence. |
| PS-003 withdrawal propagates | Partial | `ConsentWithdrawn` event published; no subscriber yet (Notification/CRM). |
| PS-004 block prevents discovery/communication | Partial | Search (`CandidateFinder`), Profile `/view` and photo content (`ProfileAccessResolver`), Matching recommendations and overrides (`MatchPrivacyGuard`), Interest send (`InterestEligibilityGuard`) all ask the decider. Chat is not built yet. |
| PS-005 caches invalidated | Done | Matching filters stored recommendations through the decider at read time; Interest subscribes to `MemberBlocked` (`InterestPrivacySafetySubscriber`) and blocks open requests and connections at once. |
| PS-006 blocker identity hidden | Done | Neutral reason code; block list shows only the caller's own blocks. |
| PS-007 matchmaker cannot override | Done | `MatchPrivacyGuard.RequireAllowedAsync` rejects inclusion overrides for withheld pairs (`matching.candidate_unavailable`); withheld candidates are dropped even as picks. |
| PS-008 hidden profiles/facets do not leak | Done | Member searches exclude `ListWithheldSubjectsAsync(..., search.discover)` (blocks, hidden and matches-only profiles, withdrawing restrictions) before results and counts; a discovery-restricted member gets `privacy_safety.restricted`. |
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
| Chat | Missing | Chat (not built) must check `chat.send` on every send and attachment download. | PS-07 |
| Member suspension | Missing | `TemporarySuspension` / `PermanentRestriction` should suspend the account (Member and Identity sessions) through an event subscriber. | PS-10 |
| Consent migration | Partial | Registration consents now reach `ConsentRecord` (event import plus startup backfill, decisions 15 and 16). Open: a backfill that sees every member and keeps the original date, channel and denials needs a paged Member contract (for example `IMemberConsentReader.ListRegistrationConsentsAsync`) from the main session; consents recorded later through `/api/members/{memberId}/consents` are not copied; Onboarding still reads `IMemberConsentReader`; the Member route is not retired. | PS-01, PS-02 |

### P1: member privacy centre and consoles

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|--------------------|
| api-client | Partial | `privacySafetyApi` covers preferences, blocks, consents and purposes; reports, restrictions, appeals and data requests are not in it yet. | PS-15 |
| Member privacy centre | Partial | Part 1 done (visibility, blocks, consents). Part 2 open: report and block actions on profile, match and interest cards, my restrictions and appeal, data requests, delegated privacy for family managers, snooze. | PS-15 |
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
| Profile | Field policies in the projection; EXIF stripping (decider check on `/view` is done). |
| Search | Done for member searches; staff searches still see every published profile by design. |
| Matching | Done (read-time filtering and override guard). |
| Interest | Done (decider on send, `MemberBlocked` subscriber). |
| Chat | Decider for `chat.send` and attachment download. |
| Notification | Subscribe to consent withdrawal; never notify the blocked or reported party. |
| Reporting | Small-cohort safeguards on safety reports. |

## Cycle 1 (2026-12-12)

Stories from lifecycle step 3, cycle 1 ([cycle-1.md](../process/cycles/cycle-1.md)); details in `jira/plan/backlog/13-privacy-safety.json`.

| Gap | Status | Story |
|-----|--------|-------|
| Member privacy centre, part 1: `privacySafetyApi`/`privacySafetyKeys`, Public Portal `/privacy` (visibility audiences, blocked list with display names and unblock, consents with withdraw), navigation item and Profile link; `expectedVersion` conflict check; `invalid_transition` on a second withdrawal. Unit tests in `PrivacyCentreTests`. Open: a TypeScript unit test for `privacyCentreMapper` (the workspace has no TS test runner), API and Playwright scenarios (step 6), the Figma screen (main session). | Done (part 1) | PS-15 (part 1) |
| Member privacy centre, part 2: report and block on cards, my restrictions and appeal, data requests. | Missing | PS-15 (part 2, not cycle 1) |
| Last-seen audience for Search and a preferences-changed event: `ActivityVisibilityReader` implements `IActivityVisibilityReader` (`ActivityAudienceMapper`, default Connections), and every preferences save writes `PrivacyPreferencesChanged` to the outbox in the same save (`PrivacyPreferenceChanger`). Unit tests in `ActivityVisibilityTests` and `PrivacyPreferenceChangeTests`. | Done | PS-18 |
| Snooze (hide for a set number of days) needs a `HiddenUntil` field and an expiry job. | Missing (follow-up) | — |
| Registration consents reach the privacy centre (QA-20261213-3): `MemberCreated` carries the consents, `PrivacySafetyMemberEventSubscriber` imports them, `RegistrationConsentBackfill` copies existing members' granted consents at startup. Unit tests in `RegistrationConsentImportTests` and Member `MemberCreatedPayloadTests`. | Done | PS-15, PS-01 |
| Blocked members show a real name (QA-20261213-4): profile display name first, Identity display name for the rest, "Member" last. Unit tests in `PrivacyCentreTests`. Open: a batched profile-name contract to replace the per-member `ISearchCandidateSource.FindAsync` call. | Done | PS-15 |
| `expectedVersion` is required on `PUT /preferences` (400 `privacy_safety.expected_version_required` when missing), so no client overwrites settings changed on another device. Unit tests in `PrivacyCentreTests`. | Done | PS-15 |
