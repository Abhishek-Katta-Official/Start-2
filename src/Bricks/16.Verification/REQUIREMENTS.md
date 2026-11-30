# Verification - Requirements

**Brick:** 16.Verification (Trust & Platform)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `verification`
**MVP:** Phone, email, photo and profile verification with checklist, remarks, history and badge. ID and professional verification in V1.
**Last updated:** 2026-11-30

## 1. Purpose

Multi-level verification so members can trust each other: profile, email, phone, identity, photo, document and professional verification.

## 2. Actors

| Actor | Responsibility |
|----|----|
| Member | Submits verifications |
| Verification Staff / Matchmaker | Reviews and decides |

## 3. Portal usage

| Portal | Usage |
|----|----|
| Public Portal | Submit, see badges |
| Data Entry Portal | Verification queue, checklist, remarks |
| Metadata Portal | Required verifications per tenant |

## 4. User stories

| ID | Story | Priority |
|----|----|----|
| US-16-01 | As a member, I want to verify my phone and email so that my profile can be submitted. | P0 |
| US-16-02 | As verification staff, I want a checklist and remarks per profile so that reviews are consistent. | P0 |
| US-16-03 | As a member, I want a verified badge so that others trust my profile. | P1 |

## 5. Acceptance criteria

**Review**

- **Given** a reviewer marks a document as Needs Information **when** the member opens their profile **then** they see what is needed and can resubmit.
- **Given** a review decision is made **when** it is saved **then** it is added to verification history with reviewer and time.

## 6. Functional requirements

| ID | Requirement |
|----|----|
| FR-16-01 | Verification types: profile, email, phone, identity, photo, document, professional. |
| FR-16-02 | Verification checklist per profile. |
| FR-16-03 | Remarks, decision and history. |
| FR-16-04 | Badges on the profile. |
| FR-16-05 | Resubmission after rejection or Needs Information. |

## 7. Business rules

| ID | Rule |
|----|----|
| BR-16-01 | Phone verification is required before profile submission. |
| BR-16-02 | ID documents are visible only to verifiers and deleted after the retention period. |

## 8. Domain model

**Aggregate root:** VerificationCase

| Entity | Table |
|----|----|
| Verification | verification.verifications |
| VerificationRequest | verification.verification_requests |
| VerificationDocument | verification.verification_documents |
| VerificationReview | verification.verification_reviews |
| VerificationHistory | verification.verification_history |

### State machine

```
NotStarted -> Pending -> UnderReview -> Approved | Rejected | NeedsInformation
Rejected / NeedsInformation -> Resubmission -> Pending
```

## 9. Domain events

| Direction | Events |
|----|----|
| Publishes | VerificationSubmitted, VerificationApproved, VerificationRejected |
| Consumes | ProfileSubmitted |

## 10. Non-functional requirements

| ID | Requirement |
|----|----|
| NFR-16-01 | Documents encrypted in Blob Storage. |
| NFR-16-02 | Availability 99.9% or better. |
| NFR-16-03 | API P95 under 500 ms for normal operations; search P95 under 1 s. |
| NFR-16-04 | Encryption in transit and at rest. |
| NFR-16-05 | Tenant isolation is mandatory: tenant context comes from the authenticated identity, never from a client-supplied tenantId. |
| NFR-16-06 | Every administrative and matchmaker action is audited (actor, tenant, action, entity, old and new value, IP, user agent, correlation id). |
| NFR-16-07 | Privacy is member-controlled and enforced on the server. |
| NFR-16-08 | DPDP Act (India) and applicable privacy obligations; soft delete is not legal erasure, so a separate anonymization workflow is required. |
| NFR-16-09 | WCAG-oriented accessibility; OWASP-oriented security. |
| NFR-16-10 | Logs, metrics and traces through OpenTelemetry. |
| NFR-16-11 | Works on phone, tablet and laptop, in browsers and as Android / iOS apps. |

## 11. Jira traceability

- SDLC epic: [SCRUM-102 EPIC-14: Profile Verification & Privacy](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-102) (Idea)
- Journey phases: [Phase 1 Onboarding](../../../docs/requirements/phase-1-onboarding.md)
- Profile verification stories: [SCRUM-69](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-69), [SCRUM-70](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-70), [SCRUM-71](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-71), [SCRUM-72](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-72), [SCRUM-73](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-73), [SCRUM-74](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-74), [SCRUM-75](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-75)

## 12. Open questions

- [ ] Accepted ID types?
- [ ] Third-party ID verification provider?

## 13. Sources

- [Planning Business Model flow PHASE: 2](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278162) (local copy: `jira/confluence/1278162-planning-business-model-flow-phase-2.md`)
- [Profile Creation Requirements](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/2588673) (local copy: `jira/confluence/2588673-profile-creation-requirements.md`)
- [Profile Creation flow Story Creation](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/2719746) (local copy: `jira/confluence/2719746-profile-creation-flow-story-creation.md`)
