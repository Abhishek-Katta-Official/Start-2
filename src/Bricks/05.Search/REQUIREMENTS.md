# Search - Requirements

**Brick:** 05.Search (Discovery & Matching)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `search`
**MVP:** Basic, advanced, preference and combined search over a SQL Server candidate projection, with configurable filters, block and discoverability rules, tenant scope, compatibility scores, saved searches, history and daily alerts.
**Last updated:** 2026-12-12

## 1. Purpose

Let a member, family delegate or matchmaker explicitly ask "find profiles that satisfy these filters". Search is not Matching: Matching asks "which profiles are most compatible?" and Search only borrows its score. Search never reads another brick's tables; it keeps its own candidate projection refreshed from Profile and Member events.

## 2. Actors

| Actor | Responsibility |
|----|----|
| Member | Searches with filters, preferences or both; saves searches and alerts |
| Family delegate | Searches for a member they manage (profile access) |
| Matchmaker | Searches for assisted members inside their branch scope |
| Bureau staff | Searches the whole bureau database including staff-only filters |
| Platform / bureau admin | Configures filters per platform, bureau and branch and watches the index |

## 3. Portal usage

| Portal | Usage |
|----|----|
| Public Portal | Search with Search, Saved and History tabs |
| Data Entry Portal | Search for member tab in the member editor |
| Metadata Portal | Search filters: overrides, revisions, index health and rebuild |

## 4. User stories

| ID | Story | Priority |
|----|----|----|
| US-05-01 | As a member, I want to filter by age, religion, location, education, career, lifestyle and family so that I find suitable profiles. | P0 |
| US-05-02 | As a member, I want to search with my active partner preferences, alone or with my own filters, so that results fit what I asked for. | P0 |
| US-05-03 | As a member, I want blocked people, hidden and suspended members never to appear so that I feel safe. | P0 |
| US-05-04 | As a member, I want to save a search and get alerts for new results so that I don't repeat it. | P1 |
| US-05-05 | As a matchmaker, I want to search for an assisted member and across my bureau so that I can shortlist candidates for families. | P1 |
| US-05-06 | As an administrator, I want to rename, hide, disable and narrow filters per bureau and branch so that each bureau searches its own way. | P1 |
| US-05-07 | As a member, I want every search mode to show only the opposite gender by default, without an override (SRCH-34). | P0 |
| US-05-08 | As a member, I want a recently active filter and an "Active this week" signal that respects last-seen privacy (SRCH-35). | P1 |
| US-05-09 | As a member, I want profiles I already contacted, accepted or declined hidden from search, with a toggle (SRCH-36). | P1 |

## 5. Acceptance criteria

**SR-001 Filtered search**

- **Given** a member applies filters **when** results load **then** only Published profiles of active members matching every filter (any value within a filter) are shown, sorted and paged.
- **Given** a Free member uses an advanced filter **when** they search **then** search.upgrade_required is returned (ADVANCED_SEARCH feature gate).

**SR-010 Preference search**

- **Given** a member has no active preferences **when** they search by preferences **then** search.preference_not_active is returned.
- **Given** preference age 25-30 and manual age 35-40 **when** a combined search runs **then** search.contradictory_filters is returned.

**SR-020 Privacy**

- **Given** A blocked B **when** either of them searches **then** the other is never returned.
- **Given** a member's own profile is not published **when** they search **then** search.profile_not_published is returned.

**SR-030 Configuration**

- **Given** a branch switches on a filter its bureau turned off **when** it saves **then** search.configuration_rejected is returned.

**SRCH-34 Gender default**

- **Given** a Male member runs a Basic search without a gender filter **when** results load **then** only Female candidates are returned.
- **Given** a member sends a gender filter that differs from the default **when** the search is validated **then** search.gender_locked is returned.

## 6. Functional requirements

| ID | Requirement |
|----|----|
| FR-05-01 | Modes Basic, Advanced, Preference and Combined; 35 catalogue fields in 9 sections with operators Equals, NotEquals, Between, GreaterThan, LessThan, In, NotIn, Contains, Exists and NotExists. |
| FR-05-02 | AND across filters, OR within one filter; each filter can include profiles that left the field empty. |
| FR-05-03 | Preference mode builds filters from the active published preference version (must-haves and exclusions) and reports criteria it could not use. |
| FR-05-04 | Sorts: recently updated, recently joined, age, height, compatibility (Matching score). Pages of 20 (max 50) within the first 1,000 results. |
| FR-05-05 | Saved searches (max 20 open) with pause, resume, archive, run, and daily or weekly in-app new-match alerts. |
| FR-05-06 | Search history for 90 days, removable by the member; sensitive filters redacted for staff without SEARCH.AUDIT.VIEW. |
| FR-05-07 | Filter overrides per platform, bureau and branch with revisions; lower levels only narrow. |
| FR-05-08 | Candidate projection refreshed from profile and member events, rebuilt at startup and reconciled nightly; health and rebuild endpoints. |

## 7. Business rules

| ID | Rule |
|----|----|
| BR-05-01 | Results exclude the searching member, blocks in both directions, unpublished profiles and inactive, suspended, closing, closed or merged members; status is re-checked when results are returned. |
| BR-05-02 | Members search only discoverable candidates; staff search inside their staff scope and may use staff-only filters. |
| BR-05-03 | Sensitive filters (religion, community, caste, income) never offer suggestion lists; caste, income and horoscope are off until the platform enables them. |
| BR-05-04 | Cards never carry contact details. |
| BR-05-05 | Every member-context search adds GENDER = opposite of the member's published gender; members and matchmakers-for-member cannot change it (search.gender_locked); staff tenant searches have no default (SRCH-34). |
| BR-05-06 | The activity filter only matches candidates whose last-seen audience is Everyone or Members; cards carry a band, never a timestamp (SRCH-35). |
| BR-05-07 | Member searches exclude counterparts of open, accepted and declined interests by default (SRCH-36). |

## 8. Domain model

**Aggregate root:** SavedSearch

| Entity | Table |
|----|----|
| CandidateSearchDocument | search.CandidateSearchDocuments |
| SavedSearch | search.SavedSearches |
| SearchExecution | search.SearchExecutions |
| SearchFieldSetting | search.SearchFieldSettings |
| SearchConfigurationRevision | search.SearchConfigurationRevisions |

## 9. Domain events

| Direction | Events |
|----|----|
| Publishes | search.new_matches notification |
| Consumes | Profile events (IProfileEventSubscriber), Member events (IMemberEventSubscriber) |

## 10. Non-functional requirements

| ID | Requirement |
|----|----|
| NFR-05-01 | Search P95 under 1 s; 5 s timeout returns search.timeout. |
| NFR-05-02 | Indexes on discoverability, update time, tenant and branch. |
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

- [ ] When should OpenSearch replace the SQL Server projection (profile count threshold)?
- [ ] Should alerts also go by email or push, and should immediate alerts exist?

## 13. Sources

- [Planning Business Model flow PHASE: 1](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278137) (local copy: `jira/confluence/1278137-planning-business-model-flow-phase-1.md`)
- [Planning Business Model flow PHASE: 2](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278162) (local copy: `jira/confluence/1278162-planning-business-model-flow-phase-2.md`)
