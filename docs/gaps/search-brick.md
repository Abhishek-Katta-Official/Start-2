# Search brick: gaps

This file compares "05. Search — Detailed Functional & Technical Requirements" (`docs/specs/05-search.md`) with the code in `src/Bricks/05.Search`, its tests, the api-client and the portal screens. The stories are SRCH-01 to SRCH-33 in `jira/plan/backlog/11-search.json` (epic EPIC-12); acceptance criteria are SR-001 to SR-038.

Last reviewed: 2026-12-05 (checked against the code, not against earlier docs).

Paths below are relative to `src/Bricks/05.Search/` unless they start with `src/`, `tests/`, `packages/` or `apps/`.

Overall coverage: about 65% of the spec. Phases 1 and 2 (core search, preference and combined search, privacy and blocks, saved searches and history) are mostly built. Phase 3 (assignment-based matchmaker search, facets, analytics, immediate alerts) and Phase 4 (geo, cursor paging, retries) are mostly missing. Integration, authorization and performance tests are missing.

## Decisions taken

| # | Decision | What the code does |
|---|----------|--------------------|
| 1 | Projection store | The spec suggests PostgreSQL with OpenSearch later. The project uses SQL Server by decision, so the projection is the `search.CandidateSearchDocuments` table. |
| 2 | Read model ownership | Search never reads Profile or Member tables. It refreshes its projection through `ISearchCandidateSource`, `IMemberStatusReader` and `IMemberPlacementReader` (SharedKernel), triggered by profile and member events. |
| 3 | Blocks | No brick stored blocks, so `MemberBlock` was added to the PrivacySafety brick (`/api/privacy-safety/blocks`, `IMemberBlockReader`). |
| 4 | Scoring | Search never scores. Compatibility comes from Matching through `IMatchScoreReader`; when Matching fails, results come back without scores. |
| 5 | Member search moved | The member search in the Profile brick (`POST /api/profiles/search`) was removed. Profile keeps `staff-search` for the Data Entry Portal member lists. |
| 6 | One execute route | `/execute` takes `mode` (Basic, Advanced, Preference, Combined) instead of separate `/basic`, `/advanced`, `/preferences`, `/combined` routes (the spec allows this). Routes are `/api/search/...`, not `/api/v1/search` (CLAUDE.md wins). |
| 7 | Actors instead of modes | Matchmaker, tenant and delegate search are workspaces (`/members/{id}`, `/staff`) and `SearchActorKind`, not extra `SearchMode` values. Quick search and global admin search are not separate presets. |
| 8 | Request = history | `SearchExecution` plays the spec's `SearchRequest` and `SearchHistory`; `SavedSearch` carries the alert settings (no separate `SearchAlertSubscription`). No `SearchResultSnapshot` is stored (the spec makes it optional). |
| 9 | Field definitions in code | The 35 field definitions live in `SearchFieldCatalogue` (code), not in a `SearchFieldDefinition` table; only overrides are stored (`SearchFieldSetting`). |
| 10 | Error codes | Codes follow the project style (`search.invalid_filter`), not `SEARCH_INVALID_FILTER`. |

## Coverage by spec section

### Entities and data (spec section 5, SRCH-01, SRCH-02)

| Spec item | Status | Evidence / gap |
|-----------|--------|----------------|
| SearchRequest | Partial | `Matrimony.Search.Domain/Entities/SearchExecution.cs` records actor, member, mode, source, preference version, configuration version, filters, sort, page, count, duration. Missing: tenant/branch, `SearchSessionId`, `StartedAt`/`CompletedAt`, `ErrorCode`. Status is always `Completed`; failed and timed-out searches are not recorded. |
| SavedSearch | Partial | `Domain/Entities/SavedSearch.cs`. Missing `IsPreferenceBased` and a pinned `PreferenceVersionId` (always follows the latest active version, which is the spec default). |
| SearchHistory | Done | Same `SearchExecution` rows, `IsHiddenFromHistory`, `Domain/Rules/SearchHistoryRules.cs`. |
| SearchResultSnapshot | Missing (optional) | Not stored. |
| SearchFieldDefinition | Partial | `Domain/Values/SearchFieldDefinition.cs`, `Domain/Rules/SearchFieldCatalogue.cs` (code, not a table). No `IsActive` / retirement flag, no `GEO` data type. |
| SearchFieldConfiguration | Partial | `Domain/Entities/SearchFieldSetting.cs`, `Domain/Values/SearchFieldOverride.cs`: label, help text, order, visible, enabled, operators, min, max. Missing: placeholder, `IsRequired`, `IsSearchable` separate from enabled, `DefaultOperator`, `EffectiveFrom`/`EffectiveTo`. |
| SearchIndexDocument | Done | `Domain/Entities/CandidateSearchDocument.cs` with `SourceVersion`, `IndexedOn`, `ProjectionVersion`, tenant/branch; DOB stored, age derived at query time (`Domain/Rules/CandidateAgePredicates.cs`). |
| SearchAlertSubscription | Partial | Merged into `SavedSearch` (`AlertFrequency`, `LastAlertedOn`, `KnownCandidateIds`). |
| SearchExecutionMetric | Missing (optional) | Duration is on `SearchExecution`; no metrics emitted. |
| Database indexes | Partial | `Infrastructure/Persistence/Configurations/*`: unique `CandidateUserId`, `(IsDiscoverable, ProfileUpdatedOn)`, `(TenantId, BranchId)`, `(OwnerUserId, Status)`, `(MemberUserId, ExecutedOn)`, `(RequestedByUserId, ExecutedOn)`. Filter columns (gender, DOB, city, education) live in the owned `Facts` type and are not indexed. Migrations `InitialCreate`, `SearchSpecification`. |

### Filters and query rules (spec sections 2 and 3, SRCH-03, SRCH-05, SRCH-06, SRCH-10, SRCH-11)

| Spec item | Status | Evidence / gap |
|-----------|--------|----------------|
| Basic filters | Done | Gender, age, height, marital status, children, mother tongue; profile status is system-controlled. `SearchFieldCatalogue`. |
| Religion and community | Partial | Religion, community, caste (sensitive; caste off by default). Missing sub-community, sub-caste, gotra, religious practices (Profile has no such data). |
| Education | Partial | Level and field. Missing qualification, university type/name, education country. |
| Career and income | Partial | Occupation, employment type, industry, work country, income range (sensitive, off by default). Missing job level, currency, working state/city, work location. |
| Location | Partial | Country, state, city (multi-select IN), native place. Missing distance radius, NRI status, relocation willingness. |
| Lifestyle | Partial | Diet, smoking, drinking, fitness. Missing hobbies, languages, lifestyle values. |
| Family | Partial | Family type, values, status. Missing family location. |
| Horoscope | Done | Rashi, nakshatra, manglik, horoscope available. |
| Operators | Partial | `Domain/Enums/SearchOperator.cs` has all except `WITHIN_RADIUS`; per-type sets in `Domain/Rules/SearchOperatorSets.cs`. |
| AND across fields, OR within one, omission = no restriction | Done | `Domain/Rules/CandidatePredicates.cs`, `Infrastructure/Repositories/Querying/CandidateQueryExtensions.cs`; tests `tests/Matrimony.Search.Tests/CandidatePredicateTests.cs`. |
| Contradictions rejected | Done | `Domain/Rules/SearchContradictionRules.cs`, `SearchContradictionTests.cs`. |
| Server-side validation of codes, operators, values, ranges | Partial | `Domain/Rules/SearchFilterValidation.cs`, `SearchValueChecks.cs`. Values are checked only for fields with fixed options; free lookups (community, occupation, city …) accept any string (SR-008). No field dependencies, no `IsRequired`. |
| Preference-based search | Done | `BusinessLogicServices/Helpers/SearchPlanner.cs` reads `IMatchPreferenceSource`; `Domain/Rules/PreferenceSearchFilters.cs` turns must-haves into filters, applies exclusions keeping unknowns, ignores preferred; records version. Tests `PreferenceSearchFilterTests.cs`. |
| Combined search | Done | Preference filters AND manual filters, contradictions rejected (`SearchPlanner.Combine`). |
| Missing-data policy | Partial | Per-request `includeUnknown` switch only. No configured per-field unknown policy and no distinction between not supplied, undisclosed, incomplete and not applicable. |

### Workflow, sorting, paging (spec section 4, SRCH-16, SRCH-17)

| Spec item | Status | Evidence / gap |
|-----------|--------|----------------|
| 10-step pipeline | Done | `Helpers/SearchRunner.cs`, `SearchContextResolver.cs`, `SearchFieldResolver.cs`, `SearchPlanner.cs`, `CandidateFinder.cs`, `CandidateEligibilityChecker.cs`, `SearchExecutionRecorder.cs`. No events are emitted at step 10. |
| Sorts | Partial | `Infrastructure/Repositories/Querying/CandidateSortExtensions.cs`: updated, joined, age, height, compatibility (`Domain/Rules/CompatibilityRanking.cs`, 500-candidate window) with `CandidateUserId` tie-break. Missing distance and recommended order. |
| Paging | Partial | `Domain/Rules/SearchPagingRules.cs`: default 20, max 50, 1,000-result window. No cursor paging. The total count is taken before the result-time recheck, so a page can be shorter than the page size and the total can include candidates that were then removed. |
| Timeout | Done | 5-second linked token in `CandidateFinder.FindAsync`, `search.timeout`. |

### Index and synchronization (spec section 6, SRCH-07, SRCH-08, SRCH-09, SRCH-30)

| Spec item | Status | Evidence / gap |
|-----------|--------|----------------|
| Profile and member events | Done | `Services/SearchProfileEventSubscriber.cs`, `SearchMemberEventSubscriber.cs` enqueue `CandidateProjectionBuilder.RefreshAsync`, which re-reads the source (so duplicates are harmless, unique index on `CandidateUserId`). |
| Preference events | Not needed | Preferences are read live at execution through `IMatchPreferenceSource`. |
| Privacy visibility and tenant events | Missing | No `PrivacyVisibilityChanged` contract exists; tenant/branch moves are caught only if Member raises an event. |
| Retry, backoff, dead-letter | Missing | A failed refresh job is dropped; the nightly reconciliation (`Services/SearchSchedule.cs`, 04:00 UTC) repairs it. No event version or duplicate detection beyond the re-read. |
| Full reindex and health | Partial | `Services/SearchIndexRebuilder.cs` (batches of 200, orphans withdrawn), `GET /index/health`, `POST /index/rebuild`. The API rebuild runs inside the HTTP request, not as a resumable background job; no index-lag metric. |
| Immediate privacy enforcement | Partial | Blocks are read synchronously on every search (`CandidateFinder.ListExcludedAsync`). Profile publication and member status are rechecked at result time for member searches (`CandidateEligibilityChecker`). Staff searches and saved-search alerts skip the recheck. No member-level "hide my profile" or consent check, because no such contract exists. |
| Age handling | Done | Age computed from DOB at query time with `SearchClock` (`Domain/Rules/CandidateAgePredicates.cs`); DOB not returned. Business timezone and leap-year tests are thin (one theory in `CandidatePredicateTests.cs`). |

### Result privacy and DTO (spec 6.5, 8.2, SRCH-14, SRCH-18)

| Spec item | Status | Evidence / gap |
|-----------|--------|----------------|
| Eligibility (published, active, not self, blocks both ways) | Done | `Domain/Rules/CandidateDiscoverability.cs`, `CandidateQueryExtensions.ApplyEligibility`, `CandidateFinder.ListExcludedAsync`. |
| Projection (field-level visibility) | Missing | `Mappers/SearchCandidateMapper.cs` returns a fixed set (age, height, marital status, city, state, country, religion, mother tongue, education, occupation, completion) to every requester. Profile field visibility settings and the candidate's own privacy choices are not applied (SR-018). |
| No contact data or addresses | Done | `DTOs/Responses/SearchCandidateResponse.cs` has no phone, email, address or exact location; display name is first name plus last initial (Profile `ProfileNameFormatter`). |
| Photo | Missing | Only `HasPhoto`; cards show initials. Needs short-lived photo URLs from Profile. |
| Card actions | Partial | Public Portal `apps/public-portal/src/components/search/SearchCandidateActions.tsx`: view profile, interest and shortlist through engagement hooks. No report/block action on the card. |

### APIs (spec section 7, SRCH-23)

| Spec item | Status | Evidence / gap |
|-----------|--------|----------------|
| `/execute`, `/validate`, `/filters`, `/filters/{code}/options` | Done | `Api/Endpoints/SearchWorkspaceEndpoints.cs` under `/me`, `/members/{memberUserId}`, `/staff`. `/options` does not check that the field is visible or enabled. |
| `/basic`, `/advanced`, `/preferences`, `/combined` | Not planned | Decision 6. |
| `/requests/{id}`, `/requests/{id}/results` | Missing | Results are synchronous only. |
| `/facets` | Missing | |
| Saved-search APIs (8 routes) | Done | `SearchWorkspaceEndpoints.MapSavedSearchEndpoints`. |
| History APIs (4 routes) | Done | `SearchWorkspaceEndpoints.MapHistoryEndpoints`; delete hides the row (kept for audit until the 90-day purge). |
| Configuration APIs | Partial | `Api/Endpoints/SearchAdministrationEndpoints.cs`: `GET /configuration/fields`, `GET|PUT /configuration/{scope}`, `GET /configuration/{scope}/revisions`. Missing create/update field definitions, separate publish, preview, `/effective`. `GET /configuration/fields?tenantId=` does not check that the caller covers that tenant. |
| Error codes | Partial | `Domain/Rules/SearchErrors.cs`; `search.forbidden` 403 and not-found 404 in `src/Host/Matrimony.Api/Errors/BusinessRuleStatusCodes.cs`. Missing subscription-limit and configuration-unavailable codes. |
| MCP tools | Partial | `Mcp/Tools/SearchTools.cs`: list fields, index health, rebuild, statistics. No execute, saved-search or history tools. |

### Configuration (spec section 9, SRCH-04)

| Spec item | Status | Evidence / gap |
|-----------|--------|----------------|
| Platform → tenant → branch, narrow only | Done | `Domain/Rules/SearchFieldConfigurationRules.cs`, `SearchFieldGuardrails.cs`, `Helpers/SearchConfigurationAuthority.cs`; tests `SearchConfigurationTests.cs`. |
| Hidden or disabled fields rejected through the API | Done | `EffectiveSearchField.CanFilter`, `SearchFilterValidation` (SR-028). |
| Versioning | Partial | Each save writes a `SearchConfigurationRevision` and publishes immediately; the version string is stored on each execution. No draft, publish step, effective dates or cache. |
| Retired fields in saved searches | Partial | Running such a search fails validation with `search.invalid_filter`; there is no explicit migration or incompatibility message. |
| Sensitive fields need platform approval | Done | Guardrails stop tenants and branches from enabling them. |

### Permissions and access (spec section 10, SRCH-15)

| Spec item | Status | Evidence / gap |
|-----------|--------|----------------|
| Permission catalogue | Done | `Domain/Rules/SearchPermissions.cs`, seeded in `src/Bricks/01.Identity/Matrimony.Identity.Domain/Catalogue/PermissionCatalogue.cs` and `RoleCatalogue.cs`. |
| Permission checks | Partial | Staff are checked for `TENANT.EXECUTE`, `MATCHMAKER.EXECUTE`, `VIEW_RESULTS`, `SAVED.*`, `HISTORY.*`, `ALERT.MANAGE`, `CONFIG.VIEW`, `CONFIG.PUBLISH`, `INDEX.REBUILD`, `AUDIT.VIEW`. `SEARCH.BASIC`, `SEARCH.ADVANCED`, `SEARCH.PREFERENCE` and `SEARCH.CONFIG.MANAGE` are never checked; members are never permission-checked (`Helpers/SearchPermissionGuard.CanAsync` returns true for non-staff). |
| Member owns saved searches and history | Done | `Helpers/SavedSearchLoader.cs`, `Services/SearchHistoryService.RequireVisibleAsync` (SR-024). |
| Delegates | Partial | `IMemberAccessReader.CanActForAsync(..., MemberAccessArea.Profile)`; no search-specific delegation area. |
| Matchmaker on assigned members | Partial | "Assigned" means "inside the staff scope" (`SearchContextResolver.CoversMemberAsync`) until the Matchmaker brick exposes assignments (SR-025). |
| Tenant and branch staff | Done | `CandidateQueryExtensions.ApplyScope`; config writes checked by `SearchConfigurationAuthority`. |
| Platform admin elevated access audited | Partial | Staff searches are recorded in `SearchExecution` with filters, but there is no audit view and no justification is captured. |
| Statistics | Partial | `GET /api/search/statistics` (policy `Staff`) counts saved searches across all tenants for any staff user. |

### Security (spec section 11, SRCH-14, SRCH-31)

| Control | Status | Evidence / gap |
|---------|--------|----------------|
| 1 Tenant isolation | Partial | Staff search is scoped. Member search spans every tenant; there is no candidate-sharing policy (spec 14.1 item 10). |
| 2 Ownership and delegation | Done | `SearchContextResolver`. |
| 3, 4, 5 Self, blocks, discoverability | Done | See result privacy above. |
| 6 Field-level visibility | Missing | See SR-018. |
| 7, 8 No contacts, no raw storage URLs | Done | No such fields in the DTO. |
| 9 Enumeration | Partial | 1,000-result window and page-size cap; no rate limit. |
| 10 Rate limiting | Missing | No rate limiter on search routes. |
| 11, 12 Validation and safe queries | Done | Field codes map to fixed expression trees (`SearchFieldCatalogue` selectors, `CandidatePredicates`); EF parameterizes values. |
| 13 No sensitive logging | Done | Only ids and codes are logged. |
| 14 Audit privileged searches | Partial | Recorded, not viewable. |
| 15 Recheck on profile open | Missing (Profile brick) | The Profile `/view` path does not consult `IMemberBlockReader`; only Interest and Shortlist do. |
| 16 Deletion and consent | Partial | Deleted or closed members are hidden by member status; no consent-withdrawal check; history of a deleted member is not cleared on `MemberDeletionRequested`. |
| Counts and facets | Partial | No facets. Exact totals are returned for any filter, including enabled sensitive ones (religion, community), which allows inference (SR-035). |

### Frontend (spec section 8, SRCH-24..SRCH-29)

| Spec item | Status | Evidence / gap |
|-----------|--------|----------------|
| Member search screens | Partial | `apps/public-portal/src/app/search.tsx` with `packages/ui/src/components/search/CandidateSearchPanel.tsx` (Search, Saved, History tabs), filters rendered from `/filters` (`SearchFilterForm.tsx`, `SearchFieldEditor.tsx`), mode and sort chips, unknown-values switch. Missing: separate alert settings, clear/reset filters, client-side range validation or `/validate` call, lookup options (`listOptions` is never called), timeout state, preference-version notice, URL state. |
| Results UI | Partial | `SearchResultList.tsx`, `SearchCandidateCard.tsx`: count, applied filters, ignored criteria, compatibility unavailable notice, previous/next paging. No facets, no photo. |
| Saved search UI | Partial | `SavedSearchList.tsx`, `SaveSearchForm.tsx`: create, run, pause/resume, archive. Editing an existing saved search (`updateSaved`) is not offered. |
| History UI | Done | `SearchHistoryList.tsx`: list, remove, clear. |
| Matchmaker search UI | Partial | Data Entry Portal `apps/data-entry-portal/src/components/editor/EditorBody.tsx` (Search for member). The bureau-wide `/api/search/staff` (`searchApi.staff`) has no screen. |
| Administration UI | Done | Metadata Portal `apps/metadata-portal/src/app/search-fields.tsx` with `SearchFieldSettingsPanel`, `SearchFieldOverrideForm`, `SearchIndexCard`. No analytics. |
| api-client | Done | `packages/api-client/src/apis/searchApi.ts`, `createSearchWorkspaceApi.ts`, `searchConfigurationApi.ts` and types. |

### Saved searches, history and alerts (SRCH-20, SRCH-21, SRCH-22)

| Spec item | Status | Evidence / gap |
|-----------|--------|----------------|
| Saved searches, 20 per member | Done | `Services/SavedSearchService.cs`, `Domain/Rules/SavedSearchRules.cs`. Limit is a constant, not configurable. |
| History, 90 days | Done | `Services/SearchHistoryPurger.cs` (03:45 UTC). Retention is a constant, not configurable. |
| Redaction of sensitive filters for staff | Done | `Domain/Rules/SearchFilterRedaction.cs`, `SEARCH.AUDIT.VIEW`. |
| Alerts | Partial | `Services/SavedSearchAlertRunner.cs` (03:15 UTC) sends in-app `search.new_matches` with a count only (no candidate ids). Daily and weekly only (no `IMMEDIATE`); no email/push; no `SavedSearchMatched` integration event; candidates come from the projection and blocks but skip the result-time publication/status recheck (SR-034). |

## Acceptance criteria

| ID | Status | Note |
|----|--------|------|
| SR-001 | Done | `/me/execute`, mode Basic. |
| SR-002 | Done | Advanced fields behind `ADVANCED_SEARCH` (`Helpers/SearchFeatureGuard.cs`). |
| SR-003 | Done | `TreatsAgeBoundsAsInclusive`. |
| SR-004 | Done | `FiltersHeightWithinARange`. |
| SR-005 | Done | `MatchesAnyOfTheValuesWithinAField`. |
| SR-006 | Done | `CandidateQueryExtensions.ApplyQuery`; no dedicated test. |
| SR-007 | Done | `RejectsAnOperatorTheFieldDoesNotAllow`. |
| SR-008 | Partial | Only fixed-option fields reject unknown values. |
| SR-009 | Done | `RejectsARangeThatStartsAfterItEnds`, `FlagsRangesThatDoNotOverlap`. |
| SR-010 | Done | `SearchPlanner.PlanPreferencesAsync`. |
| SR-011 | Done | `TurnsMustHavesIntoFiltersAndSkipsTheRest`. |
| SR-012 | Done | `SearchPlanner.Combine`. |
| SR-013 | Done | Search never writes preferences (read-only contract). |
| SR-014 | Done | `HidesSuspendedMembersAndUnpublishedProfiles`, result-time recheck. |
| SR-015 | Done | Same. |
| SR-016 | Done | `IMemberBlockReader.ListBlockedRelationsAsync`; no test. |
| SR-017 | Done | Requester id in the exclusion list; no test. |
| SR-018 | Missing | Fixed card fields. |
| SR-019 | Done | No contact or address fields. |
| SR-020 | Partial | Stable tie-break; page can shrink after recheck; no cursor. |
| SR-021 | Done | Create and update endpoints (UI cannot edit). |
| SR-022 | Done | `/saved/{id}/execute`. |
| SR-023 | Done | `/history`. |
| SR-024 | Done | Ownership checks; no API test. |
| SR-025 | Partial | Staff scope, not assignment. |
| SR-026 | Partial | Staff scope enforced; member search crosses tenants. |
| SR-027 | Done | `/filters` from effective configuration. |
| SR-028 | Done | `RejectsUnknownAndDisabledFields`. |
| SR-029 | Done | Re-read upsert; no test. |
| SR-030 | Partial | Blocks immediate; publication and status rechecked for member searches only; no privacy-visibility contract. |
| SR-031 | Done | Unique `CandidateUserId`; no test. |
| SR-032 | Partial | No retry; nightly reconciliation only. |
| SR-033 | Done | `Helpers/MatchScoreEnricher.cs` catches failures. |
| SR-034 | Partial | No result-time recheck in alerts. |
| SR-035 | Partial | Exact counts on sensitive filters; counts include candidates removed by the recheck. |
| SR-036 | Partial | Advanced-filter plan gate only; no search quotas. |
| SR-037 | Partial | Stateless by design; untested. |
| SR-038 | Done | `PreferenceVersionNumber`, filters and `ConfigurationVersion` on `SearchExecution`. |

## Stories

| Story | Status | Note |
|-------|--------|------|
| SRCH-01 Domain model | Partial | See entities. |
| SRCH-02 Database | Done | Two migrations; filter columns not indexed. |
| SRCH-03 Field catalogue | Partial | 35 fields; many spec fields missing in Profile data. |
| SRCH-04 Configuration | Partial | No draft/publish/effective dates/cache. |
| SRCH-05 Filter validation | Partial | Free lookup values not validated. |
| SRCH-06 Normalization | Done | `Domain/Rules/SearchFilterNormalizer.cs`. |
| SRCH-07 Index projection | Done | SQL Server table. |
| SRCH-08 Profile indexing | Done | |
| SRCH-09 Member eligibility indexing | Done | |
| SRCH-10 Basic search | Done | No guest preview, no quick-search preset. |
| SRCH-11 Advanced search | Partial | No `WITHIN_RADIUS`. |
| SRCH-12 Preference search | Done | No pinned version. |
| SRCH-13 Combined search | Done | |
| SRCH-14 Privacy eligibility | Partial | No field-level projection, no privacy-visibility contract, count inference. |
| SRCH-15 Tenant scope | Partial | Member search not tenant-aware; assignment not used. |
| SRCH-16 Sorting | Partial | No distance or recommended sort. |
| SRCH-17 Pagination | Partial | No cursor. |
| SRCH-18 Result DTO | Partial | No photo, no field visibility. |
| SRCH-19 Matching integration | Done | Batched `IMatchScoreReader`. |
| SRCH-20 Saved searches | Done | |
| SRCH-21 History | Done | |
| SRCH-22 Alerts | Partial | |
| SRCH-23 API | Partial | No facets, request status, config publish/preview. |
| SRCH-24 Member search UI | Partial | |
| SRCH-25 Results UI | Partial | No facets or photos. |
| SRCH-26 Saved search UI | Partial | No edit. |
| SRCH-27 History UI | Done | |
| SRCH-28 Matchmaker UI | Partial | No bureau-wide staff search screen. |
| SRCH-29 Administration UI | Partial | No analytics. |
| SRCH-30 Index reliability | Partial | No retry, dead-letter or background rebuild via API. |
| SRCH-31 Security tests | Missing | 33 domain unit tests only (`tests/Matrimony.Search.Tests`). |
| SRCH-32 Performance tests | Missing | |
| SRCH-33 Integration tests | Missing | |

## Gaps

### P0

| Gap | Story / acceptance |
|-----|--------------------|
| Apply field-level visibility to result cards (Profile visibility settings and the candidate's privacy choices) before building `SearchCandidateResponse`; religion is currently returned to every member. Needs a SharedKernel contract from Profile or PrivacySafety. | SRCH-14, SRCH-18, SR-018 |
| Member search is not tenant-aware: members see candidates of every bureau. Add an explicit candidate-sharing policy (tenant/branch) applied in `CandidateQueryExtensions`. | SRCH-15, SR-026 |
| No privacy-visibility or consent contract ("hide my profile", consent withdrawn), so such changes cannot take effect at search time. | SRCH-14, SR-030 |
| Counts leak: exact totals on sensitive filters, and totals counted before the result-time recheck. Round or suppress small counts on sensitive filters and keep count and page consistent. | SRCH-14, SR-035, SR-020 |
| No rate limiting or per-plan search quota on `/execute`. | SRCH-23, SR-036, security 9-10 |
| No API-level authorization and integration tests (cross-member history, matchmaker scope, tenant scope, disabled fields through the API, blocks both ways). | SRCH-31, SRCH-33, SR-024, SR-025, SR-026 |

### P1

| Gap | Story / acceptance |
|-----|--------------------|
| Matchmaker search uses staff scope, not assignments; needs an assignment contract from the Matchmaker brick. | SRCH-15, SR-025 |
| Saved-search alerts skip the result-time publication/status recheck. | SRCH-22, SR-034 |
| Alerts: no `IMMEDIATE`, no email/push, no `SavedSearchMatched` event to Notification. | SRCH-22 |
| Refresh jobs are not retried and have no dead-letter; rebuild through the API runs inside the request. | SRCH-30, SR-032 |
| Free lookup values are not validated against known values. | SRCH-05, SR-008 |
| Configuration: no draft and publish step, effective dates, `IsRequired`, `DefaultOperator`, placeholder, cache. `SEARCH.CONFIG.MANAGE` unused. | SRCH-04 |
| `SEARCH.BASIC`, `SEARCH.ADVANCED`, `SEARCH.PREFERENCE` are never checked. | SRCH-23 |
| `GET /configuration/fields?tenantId=` and `GET /filters/{code}/options` do not check scope or field visibility; `/statistics` shows platform-wide counts to any staff user. | SRCH-23, SR-027 |
| Failed and timed-out searches are not recorded; no tenant/branch on `SearchExecution`; no audit view of privileged staff searches. | SRCH-21, security 14 |
| Profile view does not recheck blocks when a candidate is opened from results (Profile brick). | Security 15 |
| Member deletion does not clear the member's saved searches and history. | Security 16 |
| UI: edit saved search, alert settings, clear/reset filters, `/validate` before execute, lookup options, preference-version notice, staff bureau-wide search screen. | SRCH-24, SRCH-26, SRCH-28 |
| Photo thumbnails need short-lived URLs from Profile. | SRCH-18 |

### P2

| Gap | Story / acceptance |
|-----|--------------------|
| Geographic radius search and distance sort (profiles have no coordinates). | SRCH-11, SRCH-16 |
| Facets. | SRCH-23, SRCH-25 |
| Cursor paging. | SRCH-17 |
| Recommended and last-active sorts. | SRCH-16 |
| Missing catalogue fields (sub-community, gotra, qualification, job level, NRI, relocation, hobbies, languages, family location …) once Profile holds the data. | SRCH-03 |
| Per-field unknown-value policy instead of one request switch. | SRCH-05 |
| Pinned preference version for saved searches. | SRCH-20 |
| Request status endpoints and result snapshots. | SRCH-23 |
| MCP execute, saved-search and history tools. | SRCH-23 |
| Search analytics and zero-result reports. | SRCH-29 |
| Configurable saved-search limit and history retention. | SRCH-20, SRCH-21 |
| Guest preview. | SRCH-10 |
| Performance and load tests; index the filter columns after measuring. | SRCH-32, SRCH-02 |
| OpenSearch, only when volume requires it. | SRCH-07 |

## Cycle 1 (2026-12-12)

Stories from lifecycle step 3, cycle 1 ([cycle-1.md](../process/cycles/cycle-1.md)); details in `jira/plan/backlog/11-search.json`.

| Gap | Status | Story |
|-----|--------|-------|
| Defect: the opposite-gender default is applied only in Preference mode (`PreferenceSearchFilters.Build` uses `context.MemberGender`), so Basic, Advanced and Combined member searches return same-gender profiles. It must apply in every member context and mode, without a member override (`search.gender_locked`). | Done: `SearchGenderRules` adds the system filter in every member context and mode (and saved-search alerts), refuses a different manual value (`search.gender_locked`) and a member without Male/Female gender (`search.gender_required`); `/filters` marks GENDER locked and `CandidateSearchPanel` shows it read-only. | SRCH-34 |
| No activity signal: `CandidateSearchDocument` has no `LastActiveOn`, no `ACTIVITY_LAST_ACTIVE` field, no card band; must respect the last-seen audience. Needs `IMemberActivityReader` (Identity) and `IActivityVisibilityReader` (PrivacySafety), migration `Cycle1SearchOptions`. | Done: `LastActiveOn`/`ActivityAudience` in the projection (migration `Cycle1SearchOptions`), hourly `SearchActivityRefresher` (reads the two-hour window in bounded pages of 500 through `ActivityCursor`, review item 12; the Identity list is capped, signature unchanged), `SearchPrivacySafetySubscriber`, nightly reconcile; `CandidateProjectionBuilder` also fills both fields whenever a row is created or refreshed (QA-20261213-9), so a newly published member is not blank until the hourly run; `ACTIVITY_LAST_ACTIVE` filter honouring the audience for member contexts; `activityBand` on cards (`ActivityChip`). Runtime needs ID-23 and PS-18. | SRCH-35 |
| Search results include members already contacted, accepted or declined. Needs `IInterestHistoryReader` (Interest), an `excludeContacted` option and `SavedSearches.ExcludeContacted`. | Done: `excludeContacted` on requests and saved searches (migration `Cycle1SearchOptions`), defaults per actor (`ContactedExclusionRules`), ids excluded before paging through `CandidateExclusionReader`; `isContacted` card flag and Hide/Show choice in `CandidateSearchPanel`. The chip says "Contacted", not the interest status, because `IInterestHistoryReader` returns ids only. Runtime needs INT-43. | SRCH-36 |
| Inactive profiles ranked lower; Matching "Not interested" also hidden from search. | Missing (follow-up, not cycle 1) | — |
