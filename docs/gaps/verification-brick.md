# Verification brick: gaps

This file compares "16. Verification" ([docs/specs/16-verification.md](../specs/16-verification.md), read with [00-platform-baseline.md](../specs/00-platform-baseline.md)) and the brick's [REQUIREMENTS.md](../../src/Bricks/16.Verification/REQUIREMENTS.md) with the code in `src/Bricks/16.Verification`. The spec's stories are VER-01 to VER-14 and its acceptance criteria VER-001 to VER-017. None of the spec's phases is built: the brick is still the generated scaffold.

Last reviewed: 2026-12-05.

## Decisions taken

These differences from the spec already follow from CLAUDE.md and apply when the brick is built.

| # | Decision | What the code does or must do |
|---|----------|-------------------------------|
| 1 | Stack | .NET 10, EF Core 10 on SQL Server, schema `verification` (`VerificationDbContext.SchemaName`), instead of .NET 8 and PostgreSQL. |
| 2 | Routes | The spec uses `/api/v1/verifications`. The project has no versioned routes, so endpoints go under `/api/verification` (the existing group in `VerificationEndpoints`); the spec's `/admin/...` routes become `/api/verification/admin/...`. |
| 3 | Error codes | `verification.<reason>` through `BusinessRuleException` (for example `verification.type_disabled`, `verification.consent_required`, `verification.reviewer_conflict`) instead of upper-case codes. |
| 4 | Frontend | Expo portals instead of React web: the member verification centre in the Public Portal, the reviewer console in the Data Entry Portal, type and policy administration in the Metadata Portal. |
| 5 | Vendors | Providers, storage, scanning and notification go through `Matrimony.Integrations.Abstractions` sockets (`IIdentityDocumentVerifier`, `IFileStorage`, `INotificationDispatcher`, `IBackgroundJobScheduler`), never vendor SDKs. A malware-scan socket does not exist yet and must be added there. |
| 6 | Entity names | `REQUIREMENTS.md` lists `Verification`, `VerificationRequest`, `VerificationDocument`, `VerificationHistory`; the spec lists `VerificationType`, `VerificationCase`, `VerificationEvidence`, `VerificationReview`, `VerificationResult`, `VerificationAppeal`, `VerificationConsent`, `VerificationAudit`. The spec model is the target; `REQUIREMENTS.md` (via `jira/plan/brickRequirements.json`) needs updating to match. The scaffold `VerificationRequest` is replaced by `VerificationCase`. |
| 7 | Contact verification | Phone and email OTP verification already lives in Identity (`UserContact`, `VerificationChallenge`, `ContactVerificationCompleter`). The EMAIL and PHONE types should consume Identity's result through a SharedKernel contract instead of running a second OTP flow (still to be decided with the Identity owner). |
| 8 | Consent | Spec `VerificationConsent` overlaps PrivacySafety consent. The brick should record a per-case consent snapshot and read lawful consent through `IMemberConsentReader` (SharedKernel `Members/`) or a PrivacySafety contract, not query another schema. |

## What exists today

| Area | Status | Evidence |
|------|--------|----------|
| Projects and host wiring | Done (scaffold) | 7 projects in `src/Bricks/16.Verification/`; registered in `src/Host/Matrimony.Api/Composition/BrickServiceRegistration.cs`, `BrickEndpointMapping.cs` and the MCP host's `BrickServiceRegistration.cs` / `BrickToolRegistration.cs`. |
| Persistence | Scaffold only | `Domain/Entities/VerificationRequest.cs` has only `Status` (`Pending`, `Active`, `Archived` in `Domain/Enums/VerificationRequestStatus.cs`); table `verification.VerificationRequests` from migration `20261130185623_InitialCreate`. No member, type, tenant, branch, evidence or decision fields. |
| REST | Scaffold only | `Api/Endpoints/VerificationEndpoints.cs`: `GET /api/verification`, `GET /{id}`, `POST /`, `GET /statistics`. **No `RequireAuthorization` on any of them** (see "Risky contradictions"). |
| MCP | Scaffold only | `Mcp/Tools/VerificationTools.cs`: `verification_list`, `verification_find`, `verification_create`, `verification_calculate_statistics`. |
| ID-verification socket | Partial | `Matrimony.Integrations.Abstractions/Verification/IIdentityDocumentVerifier.cs` with `IdentityDocumentCheck`, `IdentityDocumentResult`, `DocumentVerificationOutcome` (`Verified`, `Rejected`, `NeedsManualReview`); development adapter `Matrimony.Integrations/Verification/ManualReviewDocumentVerifier.cs` always returns `NeedsManualReview`. Registered in `IntegrationRegistration`, but **no brick calls it**. No `Inconclusive` outcome, no confidence, no provider reference, no provider-failure distinction. |
| File storage socket | Partial | `Storage/IFileStorage.cs` (`UploadAsync`, `CreateReadUrlAsync`, `OpenReadAsync`, `DeleteAsync`) with `LocalDiskFileStorage`. No checksum, encryption key reference, scan status or upload session. The local adapter's `CreateReadUrlAsync` returns the raw disk path, not a signed short-lived URL. |
| Photo and document moderation (overlap) | Lives in Profile | `03.Profile`: `ProfileMedia` and `ProfileDocument` (`Education`, `Employment`, `Horoscope`, `Other`) with `ApprovalStatus`, reviewer and rejection reason; queues and approve/reject under `/api/profiles/photos/*` and `/api/profiles/documents/*` (`ProfileMediaEndpoints.cs`, permissions `PROFILE.MEDIA.MODERATE`, `PROFILE.DOCUMENT.MODERATE`); file signature checks in `Profile.Domain/Rules/FileSignatures.cs`; content streamed after an access check. This is moderation of profile content, not a verification result with scope, method, policy version and expiry. |
| Data Entry Verification screen | Partial (not this brick) | `apps/data-entry-portal/src/app/verification.tsx` with tabs Queue, Photos, Documents, Approved today, Rejected today. It calls only Profile APIs (`profilesApi.listReviewQueue`, `profileModerationApi`) and Admin history (`useReviewActivity`); nothing calls `/api/verification`. |
| api-client | Missing | Only `'verification'` in `packages/api-client/src/types/BrickRoute.ts` (generic `createBrickClient`). No `verificationApi`, types or query keys. |
| Onboarding step | Partial (not this brick) | `src/Systems/01.MemberOnboarding/.../OnboardingStepChecks.cs` treats "verification" as "at least one approved photo". |
| Unit tests | Missing | No `tests/Matrimony.Verification.Tests`. |

## Coverage by spec section

| Section | Status | Notes |
|---------|--------|-------|
| 16.2 Types (EMAIL, PHONE, GOVERNMENT_IDENTITY_DOCUMENT, AGE_OR_DOB, PROFILE_PHOTO_REVIEW, PHOTO_LIVENESS/FACE_MATCH, EDUCATION_CREDENTIAL, EMPLOYMENT_CLAIM, ADDRESS_PROOF, HOROSCOPE_DOCUMENT_PRESENCE) | Missing | No type catalogue. Identity's contact OTP and Profile's photo/document moderation cover parts of EMAIL, PHONE, PROFILE_PHOTO_REVIEW and document presence outside this brick, without scope, policy or expiry. |
| 16.3 `VerificationType` | Missing | |
| 16.3 `VerificationCase` (10 statuses, case number, member, tenant, branch, subject field, timestamps, policy version, RowVersion) | Missing | Scaffold `VerificationRequest` has 3 unrelated statuses; RowVersion exists only through `AuditableEntity`. |
| 16.3 `VerificationEvidence` | Missing | |
| 16.3 `VerificationReview` | Missing | |
| 16.3 `VerificationResult` (immutable, versioned) | Missing | |
| 16.3 `VerificationAppeal` | Missing | |
| 16.3 `VerificationConsent` | Missing | |
| 16.3 `VerificationAudit` | Missing | Admin `FieldChangeRecord` captures entity field changes only for `IChangeTracked` entities and never evidence views. |
| 16.4 Workflow steps 1-12 | Missing | No request, consent check, upload, scan, review, decision, result, Profile projection, notification, expiry or appeal. |
| 16.4 Rules (upload is not verification, phone is not identity, low confidence → inconclusive, safe reason codes, expired not current, history auditable) | Missing | No rules; see risky contradiction 2. |
| 16.5 Evidence security | Missing | No private evidence container, encryption key reference, malware scan, signed URL, access audit or retention job. |
| 16.6 APIs (19 routes) | Missing | Only the 4 scaffold routes exist. |
| 16.7 Member verification centre | Missing | |
| 16.7 Reviewer console | Partial (outside brick) | Profile moderation queue in Data Entry; no assignment, secure evidence viewer, checklist, conflict check, reason codes or escalation. |
| 16.7 Admin (type/policy, providers, retention, reviewer roles, metrics) | Missing | No Metadata Portal screen. |
| 16.7 Permissions (13 `VERIFICATION.*`) | Missing | None in `Identity.Domain/Catalogue/PermissionCatalogue.cs`. |
| Events (VerificationRequested, Submitted, Approved, Rejected, Expired, Appealed) | Missing | No outbox, no SharedKernel event types or subscriber contract. |

## Acceptance criteria

| ID | Criterion | Status |
|----|-----------|--------|
| VER-001 | Disabled type cannot be requested | Missing |
| VER-002 | Consent before evidence submission | Missing |
| VER-003 | Evidence private and scanned | Missing (Profile does signature checks for its own uploads, no malware scan anywhere) |
| VER-004 | Direct object URL never exposed | Missing (`LocalDiskFileStorage.CreateReadUrlAsync` returns a disk path; Profile streams instead, which is the safe pattern to reuse) |
| VER-005 | Evidence access audited | Missing |
| VER-006 | Upload alone never verifies | Missing (no verification exists; Profile approval of a document is moderation) |
| VER-007 | Result includes scope, method, policy version | Missing |
| VER-008 | Reviewer conflict rules enforced | Missing |
| VER-009 | Inconclusive supported | Missing (socket has `NeedsManualReview` but no `Inconclusive`) |
| VER-010 | Safe member explanation and appeal | Missing |
| VER-011 | Expired verification not current | Missing |
| VER-012 | Re-verification preserves history | Missing |
| VER-013 | Badge describes exact attribute | Missing; contradicted today (see risky contradiction 2) |
| VER-014 | Deletion follows retention | Missing |
| VER-015 | Sensitive evidence excluded from logs and events | Missing (nothing to leak yet; `IdentityDocumentCheck` carries full name and DOB, so adapters must not log it) |
| VER-016 | Tenant and branch scope enforced | Missing; endpoints are anonymous |
| VER-017 | Provider failure cannot create false approval | Partial: the development adapter never approves; no exception or timeout handling exists because nothing calls it |

## Risky contradictions in current code

1. **Anonymous endpoints.** `VerificationEndpoints.cs` maps `GET /api/verification`, `GET /{id}`, `POST /` and `GET /statistics` with no `RequireAuthorization`, and `CreateAsync` uses `Results.Created` instead of one-expression `ToOkAsync` style. Anyone can create and list verification records. Before any real field is added these must be secured or removed (VER-016).
2. **"Verified" means "published".** `apps/public-portal/src/mappers/profileStatusMapper.ts` labels a `Published` profile "verified" and shows "Your profile is verified and published". This contradicts baseline rule 9 ("Verification describes only the evidence and attribute checked") and VER-013/VER-006: publication approval is not an attribute verification.
3. **Onboarding treats one approved photo as "Verification".** `OnboardingStepChecks` and `OnboardingWorkflow` call the step "Verification" with "The bureau approves at least one photo". It should read a Verification-brick result (for example PHONE or PROFILE_PHOTO_REVIEW) through a SharedKernel contract, or be renamed to photo approval.
4. **Two document stores.** Profile already stores Education, Employment and Horoscope documents with approve/reject. If Verification adds its own evidence for EDUCATION_CREDENTIAL, EMPLOYMENT_CLAIM and HOROSCOPE_DOCUMENT_PRESENCE without a boundary decision, members will upload the same file twice and get two conflicting statuses.
5. **REQUIREMENTS.md disagrees with the spec**: different state machine (`NotStarted -> Pending -> UnderReview -> Approved | Rejected | NeedsInformation`) and entity list; BR-16-01 (phone verification before submission) is enforced by Identity registration today, not by this brick.

## Gaps

### P0: foundation (case workflow, security, authorization)

| Area | Gap | Story / acceptance |
|------|-----|--------------------|
| Secure the scaffold | Add authorization to the existing routes or replace them with the spec routes; drop `verification_create` without scope. | VER-14, VER-016 |
| Type catalogue | `VerificationType` with evidence schema, consent type, risk, validity, automation and manual-review flags, `IsActive`, `PolicyVersion`; seed EMAIL, PHONE, PROFILE_PHOTO_REVIEW, AGE_OR_DOB, EDUCATION_CREDENTIAL, EMPLOYMENT_CLAIM, HOROSCOPE_DOCUMENT_PRESENCE; seed GOVERNMENT_IDENTITY_DOCUMENT and ADDRESS_PROOF disabled; no biometric types. `GET /types`. | VER-01, VER-001 |
| Case workflow | `VerificationCase` with case number sequence, member, tenant, branch (from `IMemberPlacementReader`), subject field, the 10 statuses and a tested transition rule class in `Domain/Rules`; create, list own, get, submit, withdraw. | VER-02, VER-006 |
| Consent | `VerificationConsent` captured before evidence; withdrawn consent blocks submission; policy version pinned on the case. | VER-03, VER-002 |
| Secure upload | Upload session, sanitized file name, media type and size limits, checksum, private container, streaming content endpoint after access check (reuse Profile's `FileSignatures` approach inside this brick, never Profile code). | VER-04, VER-003, VER-004 |
| Scanning | New malware-scan socket in `Matrimony.Integrations.Abstractions` with a development adapter; `ScanStatus` gates review. | VER-05, VER-003 |
| Review and decision | `VerificationReview` (approve, reject, request more info, escalate) with controlled reason codes and restricted notes; `VerificationResult` immutable with outcome VERIFIED / NOT_VERIFIED / INCONCLUSIVE, scope statement, attributes, method, policy version, valid-until, result version. | VER-06, VER-007, VER-009 |
| Permissions and scope | 13 `VERIFICATION.*` permissions in the Identity catalogue (Identity owns the seed); member ownership or delegate access via `IMemberAccessReader`; staff scope via `IStaffScopeReader`. | VER-14, VER-016 |
| Evidence audit | `VerificationAudit` for every evidence view, download and decision; `GET /admin/audit`. | VER-14, VER-005 |
| Outbox and events | `VerificationOutboxMessages` in the same save; events carry ids, type code and outcome only, never evidence, names or notes. | VER-08, VER-015 |
| Unit tests | `tests/Matrimony.Verification.Tests` for transitions, consent, type enablement, scope, outcome mapping. | VER-14 |

### P1: results in use, provider, expiry, appeal, UI

| Area | Gap | Story / acceptance |
|------|-----|--------------------|
| Provider adapter | Call `IIdentityDocumentVerifier`; extend the socket additively with `Inconclusive`, provider reference and failure; timeouts and exceptions map to manual review, never to VERIFIED. | VER-07, VER-017, VER-009 |
| Reviewer queue | Queue with filters, assignment, conflict check (reviewer not the member, not a relative or assigned matchmaker per policy), escalation. | VER-06, VER-008 |
| Profile projection and badges | SharedKernel contract (for example `IVerificationStatusReader` or a `VerificationEventEnvelope` subscriber) so Profile shows a badge naming the exact attribute and expiry; fix the "verified" wording in the Public Portal. | VER-08, VER-013 |
| Expiry worker | Daily job on `IBackgroundJobScheduler` moving results past `ValidUntilUtc` to EXPIRED, emitting `VerificationExpired`, scheduling re-verification; re-verification creates a new case and result version. | VER-09, VER-011, VER-012 |
| Appeal | `VerificationAppeal` (OPEN, REVIEWING, UPHELD, OVERTURNED, CLOSED) with a different reviewer; safe member explanation from reason codes. | VER-10, VER-010 |
| Member centre (Public Portal) | Types with scope, consent, upload, status, result, expiry, appeal; api-client `verificationApi`, types, `verificationKeys`. | VER-11 |
| Reviewer console (Data Entry) | Replace or extend the current Verification screen with cases, secure evidence viewer, checklist, reason codes; keep Profile photo/document moderation as its own tabs. | VER-12 |
| Notification | `INotificationDispatcher` templates for requested, more info, decided, expiring. | VER-02 |
| Onboarding alignment | Onboarding "Verification" step should read a Verification result through a SharedKernel contract (owned by the System layer). | VER-08 |

### P2: policy, retention, administration, hardening

| Area | Gap | Story / acceptance |
|------|-----|--------------------|
| Retention and deletion | Retention per evidence type; scheduled deletion through `IFileStorage.DeleteAsync`; handle `MemberDeletionRequested` keeping only the audit-required result summary. | VER-13, VER-014 |
| Policy publishing | Draft and publish type policy versions (`POST /admin/types/{code}/publish`); tenant-level enablement. | VER-13, VER-001 |
| Admin UI (Metadata Portal) | Types and policies, providers, retention, reviewer roles, quality and appeal metrics. | VER-13 |
| Encryption | `EncryptionKeyReference`, encryption at rest via the storage socket; signed short-lived URLs in the real Blob adapter. | VER-05, VER-004 |
| MCP tools | Read-only tools over cases and summaries without evidence; no decision tools until MCP has authentication. | VER-14 |
| Security tests | API-level authorization, evidence-leak (logs/events) and provider-failure tests. | VER-14, VER-015, VER-017 |
| Tenant isolation | Waits for tenant resolution (`PlatformTenantContext` placeholder, JP7-06). | VER-016 |

## Dependencies on other bricks

| Brick | Needed | Status |
|-------|--------|--------|
| Identity | `VERIFICATION.*` permissions and role grants; contact-verified facts for EMAIL/PHONE through a SharedKernel reader. | Not started |
| Member | `IMemberPlacementReader`, `IMemberAccessReader`, `IStaffScopeReader` (already in SharedKernel); `MemberDeletionRequested` event. | Available |
| Profile | Subscriber or reader for verification badges; boundary decision on `ProfileDocument` vs `VerificationEvidence`. | Not started |
| PrivacySafety | Consent source (`IMemberConsentReader` exists in SharedKernel). | Available, scope to confirm |
| Notification | Templates through `INotificationDispatcher`. | Socket available |
| Admin | Approval of high-risk type publication (optional). | Not started |

## Suggested implementation order

1. Secure or replace the scaffold endpoints; decide the Profile document boundary and EMAIL/PHONE source; update `brickRequirements.json` to the spec model.
2. Phase 1 (VER-01, VER-02, VER-03): type catalogue, case aggregate and transition rules, consent, permissions request to Identity, unit tests, migration replacing `VerificationRequests`.
3. Phase 2 (VER-04, VER-05, VER-14 audit): upload session, scan socket, private storage, streaming viewer, audit log.
4. Phase 3 (VER-06, VER-07, VER-08): review and decision, immutable results, provider adapter with failure handling, outbox events, Profile badge contract.
5. Phase 4 (VER-09, VER-10, VER-11, VER-12): expiry worker, appeals, member centre and reviewer console, api-client.
6. Phase 5 (VER-13, VER-14): retention and deletion, policy publishing, Metadata Portal admin, security tests.
