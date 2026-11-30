# Shortlist - Requirements

**Brick:** 08.Shortlist (Engagement)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `engagement`
**MVP:** Add, remove, private notes.
**Last updated:** 2026-11-30

## 1. Purpose

Let members privately save and organise candidates to decide later.

## 2. Actors

| Actor | Responsibility |
|----|----|
| Member | Shortlists profiles |
| Matchmaker | Shortlists for families |

## 3. Portal usage

| Portal | Usage |
|----|----|
| Public Portal | Shortlist and notes |
| Data Entry Portal | Shortlists for assisted members |
| Metadata Portal | Shortlist size per plan |

## 4. User stories

| ID | Story | Priority |
|----|----|----|
| US-08-01 | As a member, I want to shortlist a profile with one tap so that I can come back to it. | P1 |
| US-08-02 | As a member, I want to categorise shortlisted candidates and add private notes so that I can compare them. | P2 |

## 5. Acceptance criteria

**US-08-01 Shortlist**

- **Given** a member shortlists a profile **when** it is saved **then** the other member is not notified.
- **Given** a shortlisted member marries or is deleted **when** the shortlist loads **then** the entry is removed.

## 6. Functional requirements

| ID | Requirement |
|----|----|
| FR-08-01 | Add and remove. |
| FR-08-02 | Categories and private notes. |
| FR-08-03 | Maximum size per plan. |
| FR-08-04 | Clean up entries when the other member leaves. |

## 7. Business rules

| ID | Rule |
|----|----|
| BR-08-01 | Shortlists are private unless the business enables "who shortlisted me". |
| BR-08-02 | UNIQUE(MemberId, ShortlistedMemberId). |

## 8. Domain model

**Aggregate root:** Shortlist

| Entity | Table |
|----|----|
| ShortlistEntry | engagement.shortlists |

## 9. Domain events

| Direction | Events |
|----|----|
| Publishes | ShortlistCreated |
| Consumes | MemberStatusChanged |

## 10. Non-functional requirements

| ID | Requirement |
|----|----|
| NFR-08-01 | Optimistic UI; add/remove feels instant. |
| NFR-08-02 | Availability 99.9% or better. |
| NFR-08-03 | API P95 under 500 ms for normal operations; search P95 under 1 s. |
| NFR-08-04 | Encryption in transit and at rest. |
| NFR-08-05 | Tenant isolation is mandatory: tenant context comes from the authenticated identity, never from a client-supplied tenantId. |
| NFR-08-06 | Every administrative and matchmaker action is audited (actor, tenant, action, entity, old and new value, IP, user agent, correlation id). |
| NFR-08-07 | Privacy is member-controlled and enforced on the server. |
| NFR-08-08 | DPDP Act (India) and applicable privacy obligations; soft delete is not legal erasure, so a separate anonymization workflow is required. |
| NFR-08-09 | WCAG-oriented accessibility; OWASP-oriented security. |
| NFR-08-10 | Logs, metrics and traces through OpenTelemetry. |
| NFR-08-11 | Works on phone, tablet and laptop, in browsers and as Android / iOS apps. |

## 11. Jira traceability

- SDLC epic: [SCRUM-103 EPIC-15: Communication](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-103) (Idea)
- Journey phases: [Phase 4 Engagement](../../../docs/requirements/phase-4-engagement.md)

## 12. Open questions

- [ ] Should "who shortlisted me" be a paid feature?

## 13. Sources

- [Planning Business Model flow PHASE: 1](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278137) (local copy: `jira/confluence/1278137-planning-business-model-flow-phase-1.md`)
- [Planning Business Model flow PHASE: 2](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278162) (local copy: `jira/confluence/1278162-planning-business-model-flow-phase-2.md`)
