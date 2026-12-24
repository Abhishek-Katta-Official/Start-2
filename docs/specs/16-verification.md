# 16. VERIFICATION

Source: "Start Project System Requirements Baseline — Modules 09 to 20", version 1.0, 05 December 2026. Read [00-platform-baseline.md](00-platform-baseline.md) first for the common rules and the project adaptations.

```text
16.1 PURPOSE

Verification manages evidence-based checks of defined member attributes,
contact channels, profile claims and documents. A result must say
exactly what was checked, by which method, when and until when.
Verification is not a guarantee of safety, honesty, compatibility or
legal identity beyond its stated scope.

16.2 TYPES

Potential types: EMAIL, PHONE, GOVERNMENT_IDENTITY_DOCUMENT (only where
necessary/lawful), AGE_OR_DOB, PROFILE_PHOTO_REVIEW,
PHOTO_LIVENESS/FACE_MATCH (specialist/legal review required),
EDUCATION_CREDENTIAL, EMPLOYMENT_CLAIM, ADDRESS_PROOF (proportionate
necessity), HOROSCOPE_DOCUMENT_PRESENCE. Each type defines purpose,
lawful basis, consent, evidence schema, reviewer/provider, retention,
expiry, appeal and automation policy.

16.3 ENTITIES

VerificationType: Code, Name, Description, EvidenceSchema,
RequiredConsentType, RiskLevel, ValidityDuration, IsAutomatedAllowed,
IsManualReviewRequired, IsActive, PolicyVersion.

VerificationCase: Id, CaseNumber, MemberId, TenantId, BranchId,
VerificationTypeCode, SubjectFieldReference, Status (NOT_STARTED,
REQUESTED, EVIDENCE_PENDING, SUBMITTED, IN_REVIEW, VERIFIED, REJECTED,
EXPIRED, WITHDRAWN, APPEALED), RequestedAtUtc, SubmittedAtUtc,
DecidedAtUtc, ExpiresAtUtc, PolicyVersion, RowVersion.

VerificationEvidence: Id, VerificationCaseId, EvidenceType,
SecureStorageObjectKey, SanitizedFileName, MediaType, SizeBytes,
Checksum, ScanStatus, EncryptionKeyReference, SubmittedByUserId,
SubmittedAtUtc, RetentionUntilUtc, AccessClassification.

VerificationReview: Id, VerificationCaseId,
ReviewerUserId/ProviderReference, ReviewStage, Decision (APPROVE,
REJECT, REQUEST_MORE_INFO, ESCALATE), ReasonCode,
RestrictedReviewerNotes, ReviewedAtUtc.

VerificationResult: Id, VerificationCaseId, Outcome (VERIFIED,
NOT_VERIFIED, INCONCLUSIVE), ScopeStatement, VerifiedAttributes,
VerificationMethod, ProviderReference, PolicyVersion, VerifiedAtUtc,
ValidUntilUtc, ResultVersion.

VerificationAppeal: Id, VerificationCaseId, RequestedByUserId,
ReasonCode, Description, Status (OPEN, REVIEWING, UPHELD, OVERTURNED,
CLOSED), AssignedReviewerId, Resolution, timestamps.

VerificationConsent: MemberId, VerificationTypeCode, Purpose,
ConsentVersion, CapturedAtUtc, CapturedByUserId, WithdrawnAtUtc,
EvidenceReference.

VerificationAudit: Actor, case, evidence access/action, decision,
timestamp, correlation. Every evidence view/download is audited.

16.4 WORKFLOW AND RULES

1.  Member/operator requests an enabled verification type.
2.  Validate purpose, consent and policy version.
3.  Explain evidence and use to member.
4.  Upload through secure session.
5.  Scan file, validate content type/size.
6.  Provider/manual review.
7.  Record decision and scope.
8.  Publish immutable result.
9.  Update Profile verification projection.
10. Notify member.
11. Schedule expiry/re-verification.
12. Allow appeal where policy supports it.

An uploaded document alone is not verification. A verified phone does
not mean identity verified. Low confidence/mismatch results in
inconclusive/manual review, not automatic certainty. Rejection uses
controlled safe reason codes. Expired result is not current. Historical
results remain auditable.

16.5 EVIDENCE SECURITY

Private object storage; encryption at rest/in transit; malware scan;
short-lived signed URLs; least privilege; access audit; retention by
evidence type; no evidence in logs/events. Do not collect government ID
or biometric data unless necessary, lawful and explicitly approved. Do
not retain biometric templates without specialist approval and lawful
basis.

16.6 APIS

Base: /api/v1/verifications GET /types POST /cases; GET /cases; GET
/cases/{id} POST /cases/{id}/evidence/upload-session POST
/cases/{id}/evidence/complete POST /cases/{id}/submit; /withdraw POST
/cases/{id}/appeals GET /members/{memberId}/summary GET /admin/queue
POST /admin/cases/{id}/assign POST /admin/cases/{id}/decisions POST
/admin/cases/{id}/request-more-info GET /admin/cases/{id}/evidence POST
/admin/types/{code}/publish GET /admin/audit

16.7 FRONTEND/PERMISSIONS

Member verification centre: types, scope, consent, secure upload,
status, result, expiry and appeal. Reviewer console: queue, assignment,
secure evidence viewer, checklist, conflict check, reason codes and
escalation. Admin: type/policy, providers, retention, reviewer roles,
quality and appeal metrics.

Permissions: VERIFICATION.TYPE.VIEW, VERIFICATION.CASE.CREATE,
VERIFICATION.CASE.VIEW.OWN, VERIFICATION.EVIDENCE.UPLOAD,
VERIFICATION.CASE.WITHDRAW, VERIFICATION.APPEAL.CREATE,
VERIFICATION.REVIEW.QUEUE, VERIFICATION.REVIEW.ASSIGN,
VERIFICATION.EVIDENCE.VIEW, VERIFICATION.DECISION.MAKE,
VERIFICATION.POLICY.MANAGE, VERIFICATION.TYPE.PUBLISH,
VERIFICATION.AUDIT.VIEW.

16.8 ACCEPTANCE/JIRA

VER-001 disabled type cannot be requested. VER-002 consent before
evidence submission. VER-003 evidence private and scanned. VER-004
direct object URL never exposed. VER-005 evidence access audited.
VER-006 upload alone never verifies. VER-007 result includes
scope/method/policy version. VER-008 reviewer conflict rules enforced.
VER-009 inconclusive supported. VER-010 safe member explanation and
appeal. VER-011 expired verification not current. VER-012
re-verification preserves history. VER-013 badge describes exact
attribute. VER-014 deletion follows retention. VER-015 sensitive
evidence excluded from logs/events. VER-016 tenant/branch scope
enforced. VER-017 provider failure cannot create false approval.

Stories: VER-01 type catalogue; VER-02 case workflow; VER-03 consent;
VER-04 secure upload; VER-05 scanning/storage; VER-06 reviewer queue;
VER-07 provider adapter; VER-08 result/Profile projection; VER-09 expiry
worker; VER-10 appeal; VER-11 member centre; VER-12 reviewer UI; VER-13
policy/retention; VER-14 audit/security tests.
```

## Project additions: cycle 3

Built in cycle 3 with these project rules. CLAUDE.md wins over the spec for routes, stack and codes.

| Rule | Text | Story |
|------|------|-------|
| `verification.type_disabled` | Age, education and job can be checked. Government ID and address stay off until R-47 is decided. | VER-01 |
| `verification.consent_required` | The case records who agreed, when and to which wording version, before any upload. | VER-03 |
| `verification.scan_first` | Every file is scanned and its real type read before it is stored. | VER-05 |
| `verification.retention` | Files are deleted 30 days after the decision, at once on withdrawal or account deletion. The result stays. | VER-05 |
| `verification.open_first` | Approval needs every document opened by the approver; each opening is recorded. | VER-06, VER-14 |
| `verification.claim_changed` | A badge ends when the profile detail it covers changes. | VER-08 |
| `verification.badge_names_detail` | Badges read Age checked, Education checked or Job checked, never only "Verified". | VER-08 |
| `verification.appeal_once` | One appeal per decision within 30 days, decided by someone else. | VER-10 |
