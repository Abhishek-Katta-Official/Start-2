# Verification - Requirements

**Brick:** 16.Verification (Trust & Platform)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `verification`
**MVP:** Age, education and job compared with a document by bureau staff, with a stated scope, one appeal, expiry and a badge that names the detail. Government ID and address wait for the legal decision.
**Last updated:** 2026-12-24

## 1. Purpose

Let members trust specific details. A result says exactly what was checked, how, when and until when; it never vouches for the whole person.

## 2. Actors

| Actor | Responsibility |
|----|----|
| Member or family manager | Asks for a check, agrees, uploads, withdraws, appeals |
| Matchmaker, branch or platform staff | Reviews inside their own scope |
| Other members | Read what was checked on profiles, matches and search |

## 3. Portal usage

| Portal | Usage |
|----|----|
| Public Portal | Verification centre, What was checked on profiles, search filter |
| Data Entry Portal | Checks queue, private documents, decision, who did what |
| Metadata Portal | Later: policy and check types per tenant |

## 4. User stories

| ID | Story | Priority |
|----|----|----|
| US-16-01 | As a member, I want a chosen detail compared with a document so that families trust it. | P0 |
| US-16-02 | As a reviewer, I want one page with the detail, the documents and the decision so that reviews are fast and fair. | P0 |
| US-16-03 | As a member, I want a second reviewer when I disagree so that mistakes are corrected. | P1 |

## 5. Acceptance criteria

**Review**

- **Given** a reviewer asks for another document **when** the member opens Verification **then** they read the reason and can add a document.
- **Given** a decision is made **when** it is saved **then** reviewer, time and reason are in the history and the member is told.

**Badge**

- **Given** a checked detail changes on the profile **when** the change is saved **then** the badge ends.

## 6. Functional requirements

| ID | Requirement |
|----|----|
| FR-16-01 | Checks for age, education and job; government ID and address are listed as disabled. |
| FR-16-02 | Consent with a wording version before any document. |
| FR-16-03 | Private documents: PDF, JPG or PNG, 5 files of 10 MB, scanned, streamed only to the assigned reviewer. |
| FR-16-04 | Queue with bureau and branch scope, a 24-hour hold per reviewer, listed reasons. |
| FR-16-05 | One appeal within 30 days, decided by someone else. |
| FR-16-06 | Job checks end after 12 months with a reminder; renewals keep the history. |
| FR-16-07 | Badges on profiles, matches and search, and a search filter. |

## 7. Business rules

| ID | Rule |
|----|----|
| BR-16-01 | A badge names the exact detail; the word Verified never stands alone. |
| BR-16-02 | An upload alone never approves anything. |
| BR-16-03 | A reviewer never decides about themselves or a check they asked for or uploaded to, and opens every document before approving. |
| BR-16-04 | Documents are deleted 30 days after the decision, at once on withdrawal or account deletion. |
| BR-16-05 | Every opening of a document is recorded. |

## 8. Domain model

**Aggregate root:** VerificationCase

| Entity | Table |
|----|----|
| VerificationCase | verification.VerificationCases |
| VerificationEvidence | verification.VerificationEvidence |
| VerificationReview | verification.VerificationReviews |
| VerificationResult | verification.VerificationResults |
| VerificationAppeal | verification.VerificationAppeals |
| VerificationAuditEntry | verification.VerificationAuditEntries |

### State machine

```
EvidencePending -> Submitted -> InReview -> Verified | Rejected | Inconclusive | EvidencePending
Rejected | Inconclusive -> Appealed -> Verified | Rejected | Inconclusive
Verified -> Expired | Withdrawn; any open state -> Withdrawn
```

## 9. Domain events

| Direction | Events |
|----|----|
| Publishes | VerificationSubmitted, VerificationMoreInformationRequested, VerificationApproved, VerificationNotApproved, VerificationAppealUpheld, VerificationExpiringSoon, VerificationExpired, VerificationClaimChanged, VerificationWithdrawn |
| Consumes | ProfileSectionUpdated, MemberDeletionRequested |

## 10. Non-functional requirements

| ID | Requirement |
|----|----|
| NFR-16-01 | No document content, file name or note in logs or events. |
| NFR-16-02 | A real malware scanner before production. |
| NFR-16-03 | Availability 99.9% or better. |
| NFR-16-04 | API P95 under 500 ms for normal operations; search P95 under 1 s. |
| NFR-16-05 | Encryption in transit and at rest. |
| NFR-16-06 | Tenant isolation is mandatory: tenant context comes from the authenticated identity, never from a client-supplied tenantId. |
| NFR-16-07 | Every administrative and matchmaker action is audited (actor, tenant, action, entity, old and new value, IP, user agent, correlation id). |
| NFR-16-08 | Privacy is member-controlled and enforced on the server. |
| NFR-16-09 | DPDP Act (India) and applicable privacy obligations; soft delete is not legal erasure, so a separate anonymization workflow is required. |
| NFR-16-10 | WCAG-oriented accessibility; OWASP-oriented security. |
| NFR-16-11 | Logs, metrics and traces through OpenTelemetry. |
| NFR-16-12 | Works on phone, tablet and laptop, in browsers and as Android / iOS apps. |

## 11. Jira traceability

- SDLC epic: [SCRUM-102 EPIC-14: Profile Verification & Privacy](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-102) (Idea)
- Journey phases: [Phase 1 Onboarding](../../../docs/requirements/phase-1-onboarding.md)
- Profile verification stories: [SCRUM-69](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-69), [SCRUM-70](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-70), [SCRUM-71](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-71), [SCRUM-72](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-72), [SCRUM-73](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-73), [SCRUM-74](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-74), [SCRUM-75](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-75)

## 12. Open questions

- [ ] Legal basis for government ID and address checks?
- [ ] Third-party ID verification provider?

## 13. Sources

- [Planning Business Model flow PHASE: 2](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278162) (local copy: `jira/confluence/1278162-planning-business-model-flow-phase-2.md`)
- [Profile Creation Requirements](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/2588673) (local copy: `jira/confluence/2588673-profile-creation-requirements.md`)
- [Profile Creation flow Story Creation](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/2719746) (local copy: `jira/confluence/2719746-profile-creation-flow-story-creation.md`)
