# Search brick: gaps

This file compares "05. Search — Detailed Functional & Technical Requirements" with the code in `src/Bricks/05.Search`. The stories are SRCH-01 to SRCH-33 in `jira/plan/backlog/11-search.json` (epic EPIC-12).

Last reviewed: 2026-12-05.

## Decisions taken

| # | Decision | What the code does |
|---|----------|--------------------|
| 1 | Projection store | The spec suggests a PostgreSQL projection with OpenSearch later. The project uses SQL Server by decision, so the projection is the `search.CandidateSearchDocuments` table. |
| 2 | Read model ownership | Search never reads Profile or Member tables. It refreshes its projection through `ISearchCandidateSource`, `IMemberStatusReader` and `IMemberPlacementReader` (SharedKernel), triggered by profile and member events. |
| 3 | Blocks | The spec needs block integration, but no brick stored blocks. `MemberBlock` was added to the PrivacySafety brick (`/api/privacy-safety/blocks`, `IMemberBlockReader`). |
| 4 | Scoring | Search never scores. Compatibility comes from Matching through `IMatchScoreReader`; when Matching fails, results come back without scores. |
| 5 | Member search moved | The member search that lived in the Profile brick (`POST /api/profiles/search`) was removed. Profile keeps `staff-search`, which the Data Entry Portal still uses for its member lists. |

## Built

- Basic, Advanced, Preference and Combined modes; 35 configurable fields; AND across filters and OR within one; optional unknown values.
- Validation and contradiction checks, also available as `POST /validate`.
- Block exclusion in both directions, discoverability, result-time status recheck, staff scope, staff-only fields.
- Advanced filters behind the `ADVANCED_SEARCH` feature gate.
- Sorting (recently updated, recently joined, age, height, compatibility) with a stable tie-break; page paging with a 1,000-result window.
- Saved searches (limit 20), daily and weekly in-app alerts, history with 90-day retention and redaction for staff.
- Configuration per platform, bureau and branch with guardrails and revisions; configuration version stored on each execution.
- Projection refresh jobs, startup rebuild, nightly reconciliation, health and rebuild endpoints.
- Shared `CandidateSearchPanel` used by the Public Portal and the Data Entry Portal; Metadata Portal Search filters screen.

## Gaps

| Area | Status | Gap | Story |
|------|--------|-----|-------|
| Geographic search | Missing | No `WITHIN_RADIUS` operator: profiles have no coordinates. | SRCH-11 |
| Facets | Missing | No facet counts next to filters. | SRCH-25 |
| Photo thumbnails | Missing | Cards show initials only; photo URLs need signed URLs from Profile (PRF-31). | SRCH-18 |
| Field-level card visibility | Partial | Cards carry a fixed safe set of fields; tenant profile-field visibility settings are not applied to cards. | SRCH-14 |
| Count sensitivity | Partial | Exact totals are returned; the spec suggests rounding small counts to avoid inference. | SRCH-14 |
| Cursor paging | Missing | Only page and size. | SRCH-17 |
| Last-active and relevance sorts | Missing | No member activity data yet. | SRCH-16 |
| Immediate alerts | Missing | Alerts are daily or weekly in-app only; no email/push and no `SavedSearchMatched` integration event. | SRCH-22 |
| Guest preview | Missing | Search needs a signed-in member with a published profile. | SRCH-10 |
| Plan search limits | Missing | No per-plan daily search quota or rate limiting. | SRCH-23 |
| Matchmaker assignment | Partial | "Assigned member" means "inside the staff scope" until the Matchmaker brick has assignments. | SRCH-15 |
| Configuration drafts | Partial | Each save publishes a new revision immediately; no draft, effective date or cache. | SRCH-04 |
| Refresh retries | Partial | A failed refresh job is not retried; the nightly reconciliation repairs it. | SRCH-30 |
| Analytics | Missing | No search analytics or zero-result reports. | SRCH-29 |
| API and performance tests | Missing | Rules are unit-tested; there are no API-level authorization, integration or load tests. | SRCH-31, SRCH-32, SRCH-33 |
| OpenSearch | Not planned yet | Introduce only when the profile count requires it. | SRCH-07 |
