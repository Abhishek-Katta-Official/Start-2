# Search - Requirements

**Brick:** 05.Search (Discovery & Matching)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `search`
**MVP:** Basic and advanced search, filters, sorting, pagination, saved searches on SQL Server.
**Last updated:** 2026-11-30

## 1. Purpose

Let a member (or matchmaker) explicitly ask "find profiles that satisfy these filters". Search is not Matching: Matching asks "which profiles are most compatible?".

## 2. Actors

| Actor | Responsibility |
|----|----|
| Guest | Limited preview |
| Member / Premium Member | Search and saved searches within plan limits |
| Matchmaker | Searches the tenant database including hidden fields |

## 3. Portal usage

| Portal | Usage |
|----|----|
| Public Portal | Search, filters, saved searches |
| Data Entry Portal | Matchmaker database search |
| Metadata Portal | Available filters per plan and guest visibility |

## 4. User stories

| ID | Story | Priority |
|----|----|----|
| US-05-01 | As a member, I want to filter by age, community, location, education and income so that I find suitable profiles. | P0 |
| US-05-02 | As a member, I want to save a search and get alerts for new results so that I don't repeat it. | P2 |
| US-05-03 | As a matchmaker, I want to search all clients of my bureau so that I can shortlist candidates for families. | P1 |
| US-05-04 | As a guest, I want to browse a limited preview so that I can decide to register. | P2 |

## 5. Acceptance criteria

**US-05-01 Filtered search**

- **Given** a member applies filters **when** results load **then** only Published, Active, non-blocked profiles matching every filter are shown, sorted and paged.
- **Given** a Free member uses an advanced filter **when** they apply it **then** they are asked to upgrade (ADVANCED_SEARCH feature gate).

## 6. Functional requirements

| ID | Requirement |
|----|----|
| FR-05-01 | Basic search (gender, age, religion, location) and advanced search (all profile attributes). |
| FR-05-02 | Sort by relevance, newest, last active; stable paging. |
| FR-05-03 | Search by MemberCode. |
| FR-05-04 | Saved searches with optional alerts; search history. |
| FR-05-05 | Matchmaker tenant-wide search including members hidden from public search. |
| FR-05-06 | Start on SQL Server (indexes, full-text search); add a search projection and OpenSearch only when scale requires it. |

## 7. Business rules

| ID | Rule |
|----|----|
| BR-05-01 | Results exclude blocked, paused, married, suspended, draft and unapproved profiles. |
| BR-05-02 | Results respect privacy settings and plan feature gates. |
| BR-05-03 | Guests see blurred photos and no contact details. |

## 8. Domain model

**Aggregate root:** SavedSearch

| Entity | Table |
|----|----|
| SavedSearch | search.saved_searches |
| SearchHistory | search.search_history |
| MemberSearchPreference | search.member_search_preferences |

## 9. Domain events

| Direction | Events |
|----|----|
| Publishes | SavedSearchMatched |
| Consumes | ProfilePublished, MemberStatusChanged, MemberBlocked |

## 10. Non-functional requirements

| ID | Requirement |
|----|----|
| NFR-05-01 | Search P95 under 1 s. |
| NFR-05-02 | Indexes on gender, date of birth, tenant, status and location. |
| NFR-05-03 | Availability 99.9% or better. |
| NFR-05-04 | API P95 under 500 ms for normal operations; search P95 under 1 s. |
| NFR-05-05 | Encryption in transit and at rest. |
| NFR-05-06 | Tenant isolation is mandatory: tenant context comes from the authenticated identity, never from a client-supplied tenantId. |
| NFR-05-07 | Every administrative and matchmaker action is audited (actor, tenant, action, entity, old and new value, IP, user agent, correlation id). |
| NFR-05-08 | Privacy is member-controlled and enforced on the server. |
| NFR-05-09 | DPDP Act (India) and applicable privacy obligations; soft delete is not legal erasure, so a separate anonymization workflow is required. |
| NFR-05-10 | WCAG-oriented accessibility; OWASP-oriented security. |
| NFR-05-11 | Logs, metrics and traces through OpenTelemetry. |
| NFR-05-12 | Works on phone, tablet and laptop, in browsers and as Android / iOS apps. |

## 11. Jira traceability

- SDLC epic: [SCRUM-100 EPIC-12: Search & Preferences](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-100) (Idea)
- Journey phases: [Phase 2 Matchmaking Path](../../../docs/requirements/phase-2-matchmaking-path.md)

## 12. Open questions

- [ ] Which filters are free versus paid?
- [ ] When should OpenSearch be introduced (profile count threshold)?

## 13. Sources

- [Planning Business Model flow PHASE: 1](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278137) (local copy: `jira/confluence/1278137-planning-business-model-flow-phase-1.md`)
- [Planning Business Model flow PHASE: 2](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278162) (local copy: `jira/confluence/1278162-planning-business-model-flow-phase-2.md`)
