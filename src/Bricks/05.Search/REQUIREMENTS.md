# Search - Requirements

**Brick:** 05.Search (Discovery & Matching)
**Status:** Draft, derived from the platform diagram. Review and correct before implementation.
**Owner:** _TBD_
**Last updated:** 2026-11-30

## 1. Purpose

Let members search and filter profiles themselves, and let matchmakers search the bureau database.

## 2. Actors

- Member
- Guest (limited)
- Matchmaker

## 3. Portal usage

| Portal | Usage |
|--------|-------|
| Public Portal | Search and filter profiles, saved searches |
| Data Entry Portal | Matchmaker database search |
| Metadata Portal | Configure filters and what guests can see |

## 4. User stories

| ID | Story |
|----|-------|
| US-05-01 | As a member, I want to filter profiles by age, community, location and education. |
| US-05-02 | As a member, I want to save a search and be told when new profiles match it. |
| US-05-03 | As a matchmaker, I want to search all members of my bureau, including private fields. |
| US-05-04 | As a guest, I want to browse a limited preview before registering. |

## 5. Functional requirements

| ID | Requirement |
|----|-------------|
| FR-05-01 | Filter by any preference field; sort by newest, last active or match score. |
| FR-05-02 | Search by profile id. |
| FR-05-03 | Save searches and send alerts for new results. |
| FR-05-04 | Matchmaker search across the tenant, including members who hid their profile from public search. |
| FR-05-05 | Paging with stable ordering. |

## 6. Business rules

| ID | Rule |
|----|------|
| BR-05-01 | Results exclude blocked, paused, married and deleted members. |
| BR-05-02 | Results respect the searcher's plan limits (Subscription feature gates). |
| BR-05-03 | Guests see blurred photos and no contact details. |

## 7. Non-functional requirements

| ID | Requirement |
|----|-------------|
| NFR-05-01 | 95th percentile search response under 500 ms. |
| NFR-05-02 | Indexes on common filter fields; consider a search engine later. |
| NFR-05-03 | Works on mobile, tablet and laptop screens, as web and as Android / iOS apps. |
| NFR-05-04 | Tenant isolation, audit logging and subscription feature gates apply to every operation. |

## 8. Data

- SavedSearch: Id, MemberId, Criteria (JSONB), AlertsEnabled, LastRunOn

## 9. Integration events

- Consumes `ProfilePublished`, `MemberStatusChanged`, `MemberBlocked`.

## 10. Acceptance criteria

_Add Given / When / Then scenarios per user story._

## 11. Open questions

- [ ] Is a dedicated search engine (e.g. Elasticsearch / OpenSearch) needed at launch?
