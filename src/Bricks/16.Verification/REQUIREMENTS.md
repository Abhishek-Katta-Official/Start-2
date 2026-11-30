# Verification - Requirements

**Brick:** 16.Verification (Trust & Platform)
**Status:** Draft, derived from the platform diagram. Review and correct before implementation.
**Owner:** _TBD_
**Last updated:** 2026-11-30

## 1. Purpose

Verify phone numbers, photos and government IDs so members can trust each other.

## 2. Actors

- Member
- Matchmaker / Verifier

## 3. Portal usage

| Portal | Usage |
|--------|-------|
| Public Portal | Submit verification, see badges |
| Data Entry Portal | Review and approve verification requests |
| Metadata Portal | Configure required verifications |

## 4. User stories

| ID | Story |
|----|-------|
| US-16-01 | As a member, I want to verify my phone so my profile goes live. |
| US-16-02 | As a member, I want to upload my ID and get a verified badge. |
| US-16-03 | As a verifier, I want a queue of pending documents to approve or reject. |

## 5. Functional requirements

| ID | Requirement |
|----|-------------|
| FR-16-01 | Phone verification by OTP. |
| FR-16-02 | Photo verification (selfie compared with profile photo, manual or automated). |
| FR-16-03 | Government ID upload and review. |
| FR-16-04 | Verification badges shown on the profile. |
| FR-16-05 | Reject with a reason and allow resubmission. |

## 6. Business rules

| ID | Rule |
|----|------|
| BR-16-01 | ID documents are visible only to verifiers and deleted after the retention period. |
| BR-16-02 | A profile cannot go live without phone verification. |

## 7. Non-functional requirements

| ID | Requirement |
|----|-------------|
| NFR-16-01 | Documents stored encrypted in Blob Storage. |
| NFR-16-02 | Works on mobile, tablet and laptop screens, as web and as Android / iOS apps. |
| NFR-16-03 | Tenant isolation, audit logging and subscription feature gates apply to every operation. |

## 8. Data

- VerificationRequest: Id, MemberId, Type (Phone/Photo/Id), Status, ReviewedBy, ReviewedOn

## 9. Integration events

- Publishes `VerificationApproved`, `VerificationRejected`.

## 10. Acceptance criteria

_Add Given / When / Then scenarios per user story._

## 11. Open questions

- [ ] Which ID types are accepted?
- [ ] Use a third-party ID verification service?
