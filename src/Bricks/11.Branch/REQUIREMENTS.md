# Branch - Requirements

**Brick:** 11.Branch (Bureau Network)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `tenant`
**MVP:** Branches with a code, kind, contact, opening hours and history; open, pause and close; moves of members that the new branch accepts and the member can refuse; a branch finder.
**Last updated:** 2026-12-24

## 1. Purpose

Physical branches of a tenant (e.g. Hyderabad, Karimnagar, Warangal, Bengaluru) with their own manager, matchmakers, support and finance staff, local configuration, plans, branding, leads and members.

## 2. Actors

| Actor | Responsibility |
|----|----|
| Member | Finds a branch, sees when it is open, and can refuse a move |
| Matchmaker | Asks for a member's move |
| Branch Admin | Keeps details, hours and matchmaker records, and answers moves |
| Tenant Admin | Adds, opens, pauses and closes branches |

## 3. Portal usage

| Portal | Usage |
|----|----|
| Public Portal | Branch finder with hours; stay at my branch |
| Data Entry Portal | Branches, details, opening hours, people, history, moves |
| Metadata Portal | Roles at a branch (Users) |

## 4. User stories

| ID | Story | Priority |
|----|----|----|
| US-11-01 | As a bureau, I want each branch to have a code, kind, contact, time zone and history, so that everyone works with the same facts. | P0 |
| US-11-02 | As a bureau administrator, I want to open, pause and close branches, so that members only choose places that serve them. | P0 |
| US-11-03 | As a branch administrator, I want to see everyone with access to my branch, so that I notice when someone should not have it. | P1 |
| US-11-04 | As a member, I want to be asked before my bureau moves me to another branch, so that I do not lose my matchmaker without knowing. | P0 |
| US-11-05 | As a member, I want to know when a branch is open, so that I do not travel for nothing. | P1 |
| US-11-06 | As a branch administrator, I want one place for details, hours, people and history, so that I can keep my branch right myself. | P1 |
| US-11-07 | As a branch administrator, I want to see the moves that wait for me, so that no family waits for weeks. | P1 |
| US-11-08 | As a member, I want to find a branch by city with its hours and phone, so that I can visit or call at the right time. | P1 |
| US-11-09 | As a bureau, I want only the right people to change a branch, so that one branch cannot touch another. | P0 |

## 5. Acceptance criteria

**Open, pause and close a branch**

- **Given** a draft branch **when** an administrator opens it **then** members see it.
- **Given** a branch is paused **when** a member looks for a branch **then** it is not listed, and its own members stay.
- **Given** a branch still has members, matchmakers, staff or open moves **when** someone closes it **then** it is refused with what is left.

**A move the new branch accepts and the member can refuse**

- **Given** a member is at a branch **when** staff ask for a move **then** the member is told and stays until someone at the new branch accepts.
- **Given** a move is open **when** the member chooses to stay **then** the move ends and nothing changes.
- **Given** the new branch accepts **when** the save is interrupted **then** the move is finished later, once.
- **Given** the member changes branch, closes or deletes the membership **when** a move is open **then** the move ends.

**Opening hours in the branch's own time**

- **Given** a branch is open until 18:30 in its time zone **when** a member looks at 18:00 there **then** it says open until 18:30.
- **Given** a closed date is set **when** that day comes **then** the branch is closed and shows when it opens again.
- **Given** hours pass midnight **when** a member looks after midnight **then** the branch is still open.

## 6. Functional requirements

| ID | Requirement |
|----|----|
| FR-11-01 | Add a branch as a draft, then open, pause, reopen or close it. |
| FR-11-02 | Weekly opening hours, overnight hours and closed dates in the branch's time zone. |
| FR-11-03 | Ask to move a member; the new branch accepts or declines; the member can stay. |
| FR-11-04 | Show staff with access and matchmaker records of a branch. |
| FR-11-05 | Keep a history of every change with who and why. |
| FR-11-06 | Later: bulk moves, distance, local settings, performance. |

## 7. Business rules

| ID | Rule |
|----|----|
| BR-11-01 | A branch belongs to one active bureau; its code is unique there and never changes. |
| BR-11-02 | One active head office per bureau. |
| BR-11-03 | Closing needs no members, matchmakers, staff with access or open moves. |
| BR-11-04 | The person who asked for a move cannot accept it. |
| BR-11-05 | One open move per member; it ends after 30 days without an answer. |
| BR-11-06 | A member's own choice of branch needs no approval. |

## 8. Domain model

**Aggregate root:** Branch

| Entity | Table |
|----|----|
| BureauBranch | tenant.BureauBranches |
| BranchOpeningPeriod | tenant.BranchOpeningPeriods |
| BranchClosedDate | tenant.BranchClosedDates |
| BranchTransfer | tenant.BranchTransfers |
| BranchHistoryEntry | tenant.BranchHistoryEntries |

## 9. Domain events

| Direction | Events |
|----|----|
| Publishes | BranchCreated, BranchActivated, BranchSuspended, BranchClosed, BranchTransferRequested, BranchTransferCompleted, BranchTransferEnded |
| Consumes | MemberBranchTransferred, MemberTenantTransferred, MemberClosed, MemberMerged, MemberDeletionRequested |

## 10. Non-functional requirements

| ID | Requirement |
|----|----|
| NFR-11-01 | An accepted move is finished exactly once, also after an interruption. |
| NFR-11-02 | The finder works without location access. |
| NFR-11-03 | Availability 99.9% or better. |
| NFR-11-04 | API P95 under 500 ms for normal operations; search P95 under 1 s. |
| NFR-11-05 | Encryption in transit and at rest. |
| NFR-11-06 | Tenant isolation is mandatory: tenant context comes from the authenticated identity, never from a client-supplied tenantId. |
| NFR-11-07 | Every administrative and matchmaker action is audited (actor, tenant, action, entity, old and new value, IP, user agent, correlation id). |
| NFR-11-08 | Privacy is member-controlled and enforced on the server. |
| NFR-11-09 | DPDP Act (India) and applicable privacy obligations; soft delete is not legal erasure, so a separate anonymization workflow is required. |
| NFR-11-10 | WCAG-oriented accessibility; OWASP-oriented security. |
| NFR-11-11 | Logs, metrics and traces through OpenTelemetry. |
| NFR-11-12 | Works on phone, tablet and laptop, in browsers and as Android / iOS apps. |

## 11. Jira traceability

- SDLC epic: [SCRUM-99 EPIC-10: Multi-Tenant & Branch Management](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-99) (Idea)
- Journey phases: [Phase 2 Matchmaking Path](../../../docs/requirements/phase-2-matchmaking-path.md)

## 12. Open questions

- [ ] Will pricing differ by city or branch?
- [ ] Online booking of branch visits?

## 13. Sources

- [Planning Business Model flow PHASE: 1](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278137) (local copy: `jira/confluence/1278137-planning-business-model-flow-phase-1.md`)
- [Planning Business Model flow PHASE: 2](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278162) (local copy: `jira/confluence/1278162-planning-business-model-flow-phase-2.md`)
