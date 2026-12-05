# PrivacySafety brick: gaps

This file compares "17. PrivacySafety" ([docs/specs/17-privacy-safety.md](../specs/17-privacy-safety.md), with the common rules in [00-platform-baseline.md](../specs/00-platform-baseline.md)) and the brick's [REQUIREMENTS.md](../../src/Bricks/17.PrivacySafety/REQUIREMENTS.md) with the code in `src/Bricks/17.PrivacySafety`. The spec's stories are PS-01 to PS-17 and its acceptance criteria PS-001 to PS-024. Only a first slice of PS-06 (block) and its consumers is built; everything else is open.

Last reviewed: 2026-12-05. Overall coverage: about 8 % (1 of 17 stories partial, 0 done; 2 of 24 acceptance criteria partial).

## Decisions taken

| # | Decision | What the code does |
|---|----------|--------------------|
| 1 | Routes | The spec uses `/api/v1/privacy-safety`. The project has no versioned routes, so endpoints live under `/api/privacy-safety` (blocks at `/api/privacy-safety/blocks`). |
| 2 | Stack | .NET 10, SQL Server schema `privacy`, Expo portals instead of .NET 8, PostgreSQL and a React web app (CLAUDE.md wins). |
| 3 | Error codes | `BusinessRuleException` with `privacy.<reason>` (today only `privacy.invalid_block`). The agent brief asks for `privacy_safety.<reason>`; the prefix must be settled before more codes are added. |
| 4 | Block identity | `MemberBlock` is keyed by user id (`BlockerUserId`, `BlockedUserId`), the shared key between bricks, instead of the spec's member ids. |
| 5 | Block contract | Other bricks read blocks through `IMemberBlockReader` (SharedKernel `Safety/`), which returns every user related by a block in either direction. There is no policy decision contract yet. |
| 6 | Consent location | Consent is captured today by the Member brick (`MemberConsent`, `/api/members/{memberId}/consents`) and read by the Onboarding system through `IMemberConsentReader`. The spec makes PrivacySafety the consent authority; the move is an open gap (see P0). |

## What exists today

| Area | Evidence |
|------|----------|
| Block entity | `Matrimony.PrivacySafety.Domain/Entities/MemberBlock.cs` (blocker, blocked, private reason, `BlockedOn`); table `privacy.MemberBlocks`, unique filtered index on the pair and an index on `BlockedUserId` (`Infrastructure/Persistence/Configurations/MemberBlockConfiguration.cs`, migration `20261204203854_AddMemberBlocks`). |
| Block rules | `Domain/Rules/MemberBlockRules.cs`: no self-block, no empty id, reason at most 500 characters. |
| Block service | `BusinessLogicServices/Services/MemberBlockService.cs`: idempotent create (returns the existing row), unblock by the blocker (soft delete through `AuditingInterceptor`, so the old row stays), list own blocks. |
| Block API | `Api/Endpoints/MemberBlockEndpoints.cs`: `GET/POST /api/privacy-safety/blocks`, `DELETE /api/privacy-safety/blocks/{blockedUserId}`, policy `SignedIn`, caller from the token. The response never contains the blocker. |
| Block reader | `BusinessLogicServices/Services/MemberBlockReader.cs` implements `SharedKernel/Safety/IMemberBlockReader.cs` (both directions). |
| Search | `05.Search/.../Helpers/CandidateFinder.cs` excludes both directions at query time. |
| Interest | `07.Interest/.../Helpers/InterestEligibilityGuard.cs` rejects new requests with a neutral `NotAvailable`; `InterestSafetyEnforcer.cs` blocks open requests and closes connections when the member next reads interests or connections (lazy, not event-driven). |
| Shortlist | `08.Shortlist/.../Helpers/ShortlistAvailability.cs` shows blocked candidates as "Not available". |
| Consent (Member brick) | `02.Member/.../Entities/MemberConsent.cs` (type Terms/Privacy/Marketing/DataProcessing/ServiceCommunication, version, granted, channel Web/Mobile/Branch/Admin, captured by, evidence, withdrawn on); `MemberConsentReader.cs` gives the latest granted types to Onboarding (`OnboardingFactsReader.cs`). |
| Deletion (Member brick) | `02.Member/.../Entities/MemberDeletionRequest.cs` (Close/Delete/Anonymize with review) and the `MemberDeletionRequested` event, which Shortlist consumes. |
| Photo visibility (Profile brick) | `03.Profile/.../Enums/MediaVisibility.cs` (Public, Registered, Matches, OnRequest, Private) and the `ProfileFieldCatalogue` public/private flags with guardrails. Owned by Profile, not by a PrivacySafety policy. |
| Abuse report stub | `Domain/Entities/AbuseReport.cs` holds only `Status` (Pending/Active/Archived); `Api/Endpoints/PrivacySafetyEndpoints.cs` and `Mcp/Tools/PrivacySafetyTools.cs` are the brick template (list, find, create, statistics). |
| Frontend | `packages/api-client/src/types/BrickRoute.ts` has `'privacy-safety'`. No typed API, hooks or screens. |
| Tests | None: there is no `tests/Matrimony.PrivacySafety.Tests`. |

## Coverage by spec section

| Section | Status | Notes |
|---------|--------|-------|
| 17.2 Principles | Partial | Blocks override search, new interests and shortlist details; blocker identity is not exposed. Everything about consent, minimization, retention, sensitive-trait inference and tenant guardrails is absent. |
| 17.3 Entities | Partial (1 of 13) | `MemberBlock` covers most of `BlockRelationship` but has no `Status` (ACTIVE/REVOKED) or `RevokedAtUtc` (soft delete stands in), and `Reason` is free text, not a `ReasonCode`. `AbuseReport` is a stub. Missing: ConsentPurpose, ConsentRecord, PrivacyPreference, FieldAccessPolicy, SafetyReport, ModerationCase, SafetyRestriction, DataSubjectRequest, RetentionPolicy, PrivacyIncident, PrivacyAudit. |
| 17.4 Policy decision service | Missing | No decision contract, no ALLOW/DENY/REQUIRES_REVIEW, no field masking, obligations, fail-closed or cached decisions. Callers each call `IMemberBlockReader` and decide themselves. |
| 17.5 Block workflow | Partial | See "What exists today". Missing: `MemberBlocked`/`MemberUnblocked` events and outbox, Matching, Chat and profile-view enforcement, matchmaker override protection in Matching, cache invalidation, staff unblock process, block audit, UI. |
| 17.6 Report / moderation | Missing | `AbuseReport` has no reporter, subject, type, description, evidence, severity or moderator. Its endpoints have no authorization. |
| 17.7 Consent and data rights | Missing in this brick | Consent and deletion live in Member (see Decision 6) without purposes catalogue, channel-specific marketing, withdrawal propagation events or cross-module data-subject orchestration. |
| 17.8 Privacy-by-design | Missing | No field classification, encryption of restricted identifiers, EXIF stripping, incident procedure or small-cohort safeguards in this brick (Profile does signature checks and private storage through `IFileStorage`). |
| 17.9 APIs | Partial (3 of ~22) | Only `/blocks` (GET, POST, DELETE; DELETE takes the blocked user id, not a block id). |
| 17.10 Permissions | Missing | No `PRIVACY.*` or `SAFETY.*` permissions in the Identity catalogue; blocks use `SignedIn`, the report stub uses nothing. |

## Acceptance criteria

| ID | Status | Evidence or gap |
|----|--------|-----------------|
| PS-001 privacy preferences update | Missing | No `PrivacyPreference`. |
| PS-002 consent captures purpose/version | Missing here | Member's `MemberConsent` stores type and version, not purpose code, text version per purpose or allowed channels. |
| PS-003 withdrawal propagates | Missing | No `ConsentWithdrawn` event; only Onboarding reads consents on demand. |
| PS-004 block prevents discovery/communication | Partial | Search, new interests, open interests/connections and shortlist detail honour blocks. Matching recommendations (`06.Matching/.../Helpers/MemberExclusions.cs`, `RecommendationBuilder.cs`) ignore PrivacySafety blocks; Chat has no check; `/api/profiles/{id}/view` has no block check. |
| PS-005 caches invalidated | Partial | Search, Interest and Shortlist read blocks live, so nothing stale there; daily Matching recommendations are precomputed and are not invalidated. No `MemberBlocked` event. |
| PS-006 blocker identity hidden | Partial | Block list shows only the caller's own blocks; Interest returns a neutral reason. Not verified for notifications or Chat. |
| PS-007 matchmaker cannot override | Missing | Matching inclusion overrides (`MatchOverride.IsInclusion`) can pick a blocked candidate; no rule prevents it. |
| PS-008 hidden profiles/facets do not leak | Missing | Search facets are not block- or privacy-aware through a PrivacySafety decision; no discoverability preference. |
| PS-009 report without contacting reported member | Missing | No report workflow. |
| PS-010 evidence access audited | Missing | |
| PS-011 moderator authorization enforced | Missing | Report stub endpoints are anonymous. |
| PS-012 high-impact sanction approval | Missing | |
| PS-013 appeal supported | Missing | |
| PS-014 data request tracked cross-module | Missing | |
| PS-015 not complete before acknowledgements | Missing | |
| PS-016 legal hold supported | Missing | |
| PS-017 field decisions enforced by callers | Missing | No field decisions exist. |
| PS-018 high-risk fail-closed | Missing | |
| PS-019 audit minimizes sensitive data | Missing | No privacy audit. |
| PS-020 tenant cannot weaken platform policy | Missing | |
| PS-021 export excludes third-party data | Missing | |
| PS-022 deletion follows retention exceptions | Missing | |
| PS-023 incident records containment | Missing | |
| PS-024 tenant isolation | Missing | `MemberBlock` and `AbuseReport` are not `ITenantScoped`; waits for tenant resolution (JP7-06). |

## Gaps

### P0: safety correctness and the authority role

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|--------------------|
| Report stub is open | Risk | `GET /api/privacy-safety`, `GET /{id}`, `POST /` and `/statistics` have no `RequireAuthorization` and the host has no fallback policy, so anyone can list and create "abuse reports"; MCP exposes the same. Remove or protect before building reports. | PS-08, PS-011 |
| Matching ignores blocks | Partial | Daily recommendations and matchmaker inclusion overrides do not consult `IMemberBlockReader`, so a blocked pair can be recommended or force-included. Matching brick must exclude blocks and reject overrides on blocked pairs. | PS-06, PS-07, PS-004, PS-005, PS-007 |
| Block events | Missing | No `MemberBlocked` / `MemberUnblocked` outbox events (`PrivacySafetyOutboxMessages`), so Interest enforces lazily on the next read and Matching/Chat/Notification can't react. | PS-06, PS-07, PS-005 |
| Block lifecycle and audit | Partial | Add `Status` ACTIVE/REVOKED, `RevokedAtUtc`, revoked-by, `ReasonCode`; staff unblock through an authorized safety process; audit every change; check the blocked user exists (`IUserDirectory`). Unit tests for `MemberBlockRules`. | PS-06, PS-13 |
| Consent authority | Missing | `ConsentPurpose` catalogue with text versions and allowed channels, `ConsentRecord` with grant/deny/withdraw/expire, `GET/POST /consents`, `POST /consents/{id}/withdraw`, `ConsentGranted` / `ConsentWithdrawn` events. Decide how to migrate Member's `MemberConsent` rows and have `IMemberConsentReader` served by PrivacySafety (needs Member brick agreement). | PS-01, PS-02, PS-002, PS-003 |
| Policy decision contract | Missing | SharedKernel `IPrivacyPolicyDecider` (actor, subject, action, context, fields → ALLOW/DENY/REQUIRES_REVIEW, permitted fields, safe reason, policy version, obligations), fail-closed for high-risk actions; callers (Profile view, Search, Interest, Chat) switch to it. | PS-05, PS-017, PS-018 |
| Permissions | Missing | Seed the 21 `PRIVACY.*` / `SAFETY.*` permissions in the Identity catalogue and protect every endpoint with them. | PS-011, PS-13 |

### P1: member privacy and moderation

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|--------------------|
| Privacy preferences | Missing | `PrivacyPreference` (discoverability, photo, contact, online status, last seen, audience restrictions, version), `GET/PUT /preferences`, enforced through the decision service; reconcile with Profile's `MediaVisibility` and `contact.incomeVisibility`. | PS-03, PS-001, PS-008 |
| Field access policies | Missing | `FieldAccessPolicy` with classification and audience per field, Platform → Tenant guardrails (narrow only), versioned. | PS-04, PS-020 |
| Safety reports | Missing | Replace the stub with `SafetyReport` (reporter, reported, type, related module/resource, description, evidence via `IFileStorage`, status, severity), `POST /reports`, `GET /reports/{id}` (own only); report from profile, message or photo without contacting the reported member. | PS-08, PS-009 |
| Moderation | Missing | `ModerationCase`, queue, assign, actions, restricted notes, evidence-view audit; `/admin/moderation/*`. | PS-09, PS-010, PS-011 |
| Restrictions and appeals | Missing | `SafetyRestriction` types, approval for high-impact actions, appeal decision, `SafetyRestrictionApplied/Removed` events consumed by Search, Interest, Chat and Member (suspension). | PS-10, PS-012, PS-013 |
| Chat and profile view | Missing (other bricks) | Chat must stop messages between a blocked pair; Profile `/view` must deny blocked viewers. | PS-07, PS-004 |
| Member privacy centre | Missing | Public Portal: block list and unblock, block/report actions on profile, match and chat cards, privacy preferences, consents. api-client `privacySafetyApi`, `privacySafetyKeys`. | PS-15 |
| Moderator console | Missing | Data Entry Portal queue, case view and actions; Metadata Portal consent texts, abuse categories, privacy defaults. | PS-16 |

### P2: data rights, retention, incidents and hardening

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|--------------------|
| Data-subject requests | Missing | `DataSubjectRequest` (access, correction, export, erasure, restriction, consent withdrawal) with due dates, identity check, per-module acknowledgements before completion, `DataSubjectRequestCreated/Completed`. Today only Member's `MemberDeletionRequest` exists. | PS-11, PS-014, PS-015, PS-021, PS-022 |
| Retention and legal hold | Missing | `RetentionPolicy` per data category, legal hold, `/admin/retention-policies`. | PS-12, PS-016, PS-022 |
| Privacy audit | Missing | `PrivacyAudit` without sensitive values, `/admin/audit`. | PS-13, PS-019 |
| Incidents | Missing | `PrivacyIncident` with containment and notification decision, `/admin/privacy-incidents`. | PS-14, PS-023 |
| Privacy-by-design | Missing | Encryption of highly restricted identifiers, EXIF stripping on public derivatives (Profile media), small-cohort reporting safeguards (Reporting). | PS-04, PS-12 |
| Tenant isolation | Missing | Tenant-scope blocks, reports and cases once tenant resolution exists (JP7-06). | PS-024 |
| Security tests | Missing | No `tests/Matrimony.PrivacySafety.Tests`; no API-level authorization, leakage or fail-closed tests. | PS-17 |
| MCP tools | Partial | Tools cover only the report stub; add block, report and moderation read tools once the services exist. | PS-16 |

## Dependencies on other bricks

| Brick | Needs |
|-------|-------|
| Identity | Seed `PRIVACY.*` / `SAFETY.*` permissions and roles (moderator). |
| Member | Consent ownership move or delegation; deletion request hand-off to data-subject requests; apply suspension restrictions. |
| Profile | Block check on `/view`; privacy preferences and field policies in the projection; EXIF stripping. |
| Matching | Exclude blocks from recommendations and reject overrides on blocked pairs. |
| Interest | Switch from lazy enforcement to `MemberBlocked` events. |
| Chat | Block and restriction checks on send and on existing conversations. |
| Notification | Never tell the blocked party about a block or a report. |
| Reporting | Small-cohort safeguards on safety reports. |

## Suggested implementation order

1. Lock down or delete the anonymous `AbuseReport` stub endpoints and MCP tools; add `tests/Matrimony.PrivacySafety.Tests` with `MemberBlockRules` tests.
2. Block lifecycle (status, revoke, reason code, audit) plus outbox and `MemberBlocked`/`MemberUnblocked` events; ask the Matching, Chat and Profile agents to enforce blocks (PS-06, PS-07).
3. Permissions catalogue in Identity and endpoint policies.
4. Consent purposes and records, with the plan for Member's existing `MemberConsent` data (PS-01, PS-02).
5. Policy decision contract in SharedKernel, with privacy preferences and field access policies behind it (PS-03, PS-04, PS-05).
6. Safety reports, moderation, restrictions and appeals, then the member privacy centre and moderator console (PS-08 to PS-10, PS-15, PS-16).
7. Data-subject requests, retention, audit and incidents (PS-11 to PS-14), then security tests (PS-17).
