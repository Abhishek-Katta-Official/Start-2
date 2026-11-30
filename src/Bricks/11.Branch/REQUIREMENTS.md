# Branch - Requirements

**Brick:** 11.Branch (Bureau Network)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `tenant`
**MVP:** Branches with staff and members; branch finder.
**Last updated:** 2026-11-30

## 1. Purpose

Physical branches of a tenant (e.g. Hyderabad, Karimnagar, Warangal, Bengaluru) with their own manager, matchmakers, support and finance staff, local configuration, plans, branding, leads and members.

## 2. Actors

| Actor | Responsibility |
|----|----|
| Member | Chooses a branch in the assisted path |
| Tenant Admin | Creates branches |
| Branch Manager | Runs the branch |

## 3. Portal usage

| Portal | Usage |
|----|----|
| Public Portal | Find and choose a branch |
| Data Entry Portal | Branch management, staff |
| Metadata Portal | Branch approval and local configuration |

## 4. User stories

| ID | Story | Priority |
|----|----|----|
| US-11-01 | As a member, I want to find a branch near me so that I can get assisted matchmaking. | P1 |
| US-11-02 | As a tenant admin, I want to add a branch with address, hours and staff. | P0 |

## 5. Acceptance criteria

**Branch finder**

- **Given** a member allows location access **when** they open the branch finder **then** active branches are listed by distance.

## 6. Functional requirements

| ID | Requirement |
|----|----|
| FR-11-01 | Create and edit branches: address, geo-location, contact, hours. |
| FR-11-02 | Assign manager, matchmakers, support and finance staff. |
| FR-11-03 | Local plans, configuration and branding. |
| FR-11-04 | Deactivate a branch and move its members and leads. |

## 7. Business rules

| ID | Rule |
|----|----|
| BR-11-01 | A branch belongs to one tenant. |
| BR-11-02 | UNIQUE(TenantId, BranchCode). |

## 8. Domain model

**Aggregate root:** Branch

| Entity | Table |
|----|----|
| Branch | tenant.branches |
| BranchStaff | tenant.branch_staff |

## 9. Domain events

| Direction | Events |
|----|----|
| Publishes | BranchDeactivated |
| Consumes | TenantSuspended |

## 10. Non-functional requirements

| ID | Requirement |
|----|----|
| NFR-11-01 | Branch finder works with a typed city when location is denied. |
| NFR-11-02 | Availability 99.9% or better. |
| NFR-11-03 | API P95 under 500 ms for normal operations; search P95 under 1 s. |
| NFR-11-04 | Encryption in transit and at rest. |
| NFR-11-05 | Tenant isolation is mandatory: tenant context comes from the authenticated identity, never from a client-supplied tenantId. |
| NFR-11-06 | Every administrative and matchmaker action is audited (actor, tenant, action, entity, old and new value, IP, user agent, correlation id). |
| NFR-11-07 | Privacy is member-controlled and enforced on the server. |
| NFR-11-08 | DPDP Act (India) and applicable privacy obligations; soft delete is not legal erasure, so a separate anonymization workflow is required. |
| NFR-11-09 | WCAG-oriented accessibility; OWASP-oriented security. |
| NFR-11-10 | Logs, metrics and traces through OpenTelemetry. |
| NFR-11-11 | Works on phone, tablet and laptop, in browsers and as Android / iOS apps. |

## 11. Jira traceability

- SDLC epic: [SCRUM-99 EPIC-10: Multi-Tenant & Branch Management](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-99) (Idea)
- Journey phases: [Phase 2 Matchmaking Path](../../../docs/requirements/phase-2-matchmaking-path.md)

## 12. Open questions

- [ ] Will pricing differ by city or branch?
- [ ] Online booking of branch visits?

## 13. Sources

- [Planning Business Model flow PHASE: 1](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278137) (local copy: `jira/confluence/1278137-planning-business-model-flow-phase-1.md`)
- [Planning Business Model flow PHASE: 2](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278162) (local copy: `jira/confluence/1278162-planning-business-model-flow-phase-2.md`)
