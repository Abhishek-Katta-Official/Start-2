# Matchmaker - Requirements

**Brick:** 12.Matchmaker (Bureau Network)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `matchmaker`
**MVP:** Assignment with history, permission given by the member action by action, proposed matches, activity the member can read, caseload limit, matchmaker desk and workload.
**Last updated:** 2026-12-24

## 1. Purpose

The matchmaker is a first-class business role that turns the product into a marriage bureau platform: reviewing profiles, selecting candidates, recommending matches and coordinating families and meetings.

## 2. Actors

| Actor | Responsibility |
|----|----|
| Matchmaker | Works assigned members |
| Branch Manager | Assigns members and monitors workload |

## 3. Portal usage

| Portal | Usage |
|----|----|
| Public Portal | My matchmaker: permission, proposed matches, activity, ask for a change |
| Data Entry Portal | My members (desk), member service, workload |
| Metadata Portal | Workload limits |

## 4. User stories

| ID | Story | Priority |
|----|----|----|
| US-12-01 | As a branch manager, I want to assign members to matchmakers so that every client has an owner. | P0 |
| US-12-02 | As a matchmaker, I want a workspace of my members and next actions so that nothing is missed. | P0 |
| US-12-03 | As a member, I want to decide what my matchmaker may do in my name, for how long, and take it back at any time (MM-03). | P0 |
| US-12-04 | As a member, I want to read everything done in my name (MM-15). | P0 |
| US-12-05 | As a matchmaker, I want to recommend a match to a family with a note. | P1 |

## 5. Acceptance criteria

**Assignment**

- **Given** a matchmaker is at the limit **when** another member is assigned **then** it is refused until a supervisor raises the limit.

**MM-03 Permission**

- **Given** the member has not allowed it **when** any staff account sends an interest for them **then** it is refused.
- **Given** the member took the permission back **when** staff record it again **then** it is refused; only the member can give it.

## 6. Functional requirements

| ID | Requirement |
|----|----|
| FR-12-01 | Matchmaker records linked to user, tenant and branch. |
| FR-12-02 | One active assignment per member with reason and history. |
| FR-12-03 | Permission for sending interests, answering interests and managing the shortlist, for 30, 90 or 180 days. |
| FR-12-04 | Proposed matches with a reason; the candidate is never told. |
| FR-12-05 | Append-only activity the member reads. |
| FR-12-06 | Later: notes, tasks with SLA, introductions. |
| FR-12-07 | Performance metrics for Reporting. |

## 7. Business rules

| ID | Rule |
|----|----|
| BR-12-01 | A matchmaker only sees members of their tenant. |
| BR-12-02 | No staff account acts in a member's name without that member's active permission; platform administrators are held to it too. |
| BR-12-03 | The matchmaker does not read why a member asked for someone else. |
| BR-12-04 | All matchmaker profile edits are audited. |

## 8. Domain model

**Aggregate root:** MatchmakerAssignment

| Entity | Table |
|----|----|
| MatchmakerStaff | matchmaker.MatchmakerStaff |
| MatchmakerAssignment | matchmaker.MatchmakerAssignments |
| MatchmakerDelegation | matchmaker.MatchmakerDelegations |
| MatchmakerProposal | matchmaker.MatchmakerProposals |
| MatchmakerActivity | matchmaker.MatchmakerActivities |
| MatchmakerOutboxMessage | matchmaker.MatchmakerOutboxMessages |

## 9. Domain events

| Direction | Events |
|----|----|
| Publishes | MatchmakerAssigned, MatchmakerAssignmentEnded, MatchmakerDelegationGranted, MatchmakerDelegationRevoked, MatchmakerProposalPresented, MatchmakerProposalAnswered, MatchmakerChangeRequested |
| Consumes | Member, Interest and Shortlist events |

## 10. Non-functional requirements

| ID | Requirement |
|----|----|
| NFR-12-01 | Workspace usable on a tablet at the branch. |
| NFR-12-02 | Availability 99.9% or better. |
| NFR-12-03 | API P95 under 500 ms for normal operations; search P95 under 1 s. |
| NFR-12-04 | Encryption in transit and at rest. |
| NFR-12-05 | Tenant isolation is mandatory: tenant context comes from the authenticated identity, never from a client-supplied tenantId. |
| NFR-12-06 | Every administrative and matchmaker action is audited (actor, tenant, action, entity, old and new value, IP, user agent, correlation id). |
| NFR-12-07 | Privacy is member-controlled and enforced on the server. |
| NFR-12-08 | DPDP Act (India) and applicable privacy obligations; soft delete is not legal erasure, so a separate anonymization workflow is required. |
| NFR-12-09 | WCAG-oriented accessibility; OWASP-oriented security. |
| NFR-12-10 | Logs, metrics and traces through OpenTelemetry. |
| NFR-12-11 | Works on phone, tablet and laptop, in browsers and as Android / iOS apps. |

## 11. Jira traceability

- SDLC epic: [SCRUM-104 EPIC-16: CRM & Matchmaker Operations](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-104) (Idea)
- Journey phases: [Phase 2 Matchmaking Path](../../../docs/requirements/phase-2-matchmaking-path.md), [Phase 3 Match Engine & Recommendations](../../../docs/requirements/phase-3-match-engine-recommendations.md)
- Matchmaker profile audit: [SCRUM-90](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-90)

## 12. Open questions

- [ ] Are matchmakers paid commission on subscriptions or marriages?
- [ ] Do concierge customers get a dedicated relationship manager?

## 13. Sources

- [Planning Business Model flow PHASE: 1](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278137) (local copy: `jira/confluence/1278137-planning-business-model-flow-phase-1.md`)
- [Planning Business Model flow PHASE: 2](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278162) (local copy: `jira/confluence/1278162-planning-business-model-flow-phase-2.md`)
