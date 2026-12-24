# Verification brick: gaps

This file compares "16. Verification" ([docs/specs/16-verification.md](../specs/16-verification.md)) with the code in `src/Bricks/16.Verification`.

Overall coverage: about 75% of the stories after cycle 3. Built: VER-01 to VER-06, VER-08 to VER-12 and VER-14. Partly built: VER-13 (fixed policy in code, no admin screen). Not built: VER-07 (outside provider).

Last reviewed: 2026-12-24.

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

| 9 | Document boundary | Profile documents stay private attachments with moderation. A check always asks for its own document, with its own consent, reviewer and 30-day deletion, because the purpose is different. |
| 10 | Consent | Stored on the case with person, time and wording version. No separate consent row. |
| 11 | Provider and biometrics | No outside provider, face match or government ID until the owner decides (R-07, R-47). Approval is always a person's decision, so a provider failure can't approve anything. |

## Acceptance criteria

| ID | Criterion | Status |
|----|-----------|--------|
| VER-001 | Disabled type cannot be requested | Done |
| VER-002 | Consent before evidence submission | Done |
| VER-003 | Evidence private and scanned | Partial: private and scanned before storing, but the only scanner is the development one (R-49) |
| VER-004 | Direct object URL never exposed | Done (streamed by the API) |
| VER-005 | Evidence access audited | Done |
| VER-006 | Upload alone never verifies | Done |
| VER-007 | Result includes scope, method, policy version | Done |
| VER-008 | Reviewer conflict rules enforced | Done for the member, requester, uploader and first reviewer. Relatives and assigned matchmakers are not excluded |
| VER-009 | Inconclusive supported | Done |
| VER-010 | Safe member explanation and appeal | Done |
| VER-011 | Expired verification not current | Done |
| VER-012 | Re-verification preserves history | Done |
| VER-013 | Badge describes exact attribute | Done |
| VER-014 | Deletion follows retention | Done (hourly job) |
| VER-015 | Sensitive evidence excluded from logs and events | Done |
| VER-016 | Tenant and branch scope enforced | Done |
| VER-017 | Provider failure cannot create false approval | Not applicable yet (no provider) |

## Open gaps

| Priority | Gap | Story |
|----------|-----|-------|
| P0 before production | A real malware scanner behind `IMalwareScanner` | VER-05, R-49 |
| P0 before production | Legal review of consent and scope texts | VER-03, R-48 |
| P1 | Outside ID provider with a safe fallback to manual review | VER-07, R-07 |
| P1 | The onboarding step called "Verification" only means one approved photo. Rename it or read a result | SYS1-16 |
| P2 | Policy, retention and check types per tenant in the Metadata Portal | VER-13, BL-14-05 |
| P2 | Exclude a member's own matchmaker from reviewing, if a bureau wants it | VER-06 |
| P2 | Encryption key reference and signed URLs with the Azure Blob adapter | BL-14-01, BL-20-03 |
| P2 | Email and phone as checks, read from Identity | VER-01 |
| P2 | Review quality and appeal numbers | VER-13 |
