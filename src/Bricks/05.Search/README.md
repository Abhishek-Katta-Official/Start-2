# 05 - Search

**Group:** Discovery & Matching
**Main entities:** `CandidateSearchDocument` (projection), `SavedSearch`, `SearchExecution`
**REST route:** `/api/search`
**MCP tool prefix:** `search_`

## Responsibility

Explicit, filter-driven search over published profiles for members, family delegates, matchmakers and bureau staff: basic, advanced, preference-based and combined search, saved searches with alerts, search history, and filter configuration per platform, bureau and branch. Search is not Matching: it only borrows Matching's score for sorting and display.

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md). Backlog: SRCH-01..SRCH-33 in `jira/plan/backlog/11-search.json`. Open gaps: [docs/gaps/search-brick.md](../../../docs/gaps/search-brick.md).

## How it works

- **Projection.** `CandidateSearchDocument` (schema `search`) holds one row per profile owner with the searchable facts (`CandidateFacts`), profile and member status, tenant and branch, and `IsDiscoverable`. It is built only through SharedKernel contracts: `ISearchCandidateSource` (Profile), `IMemberStatusReader` and `IMemberPlacementReader` (Member). `SearchProfileEventSubscriber` and `SearchMemberEventSubscriber` enqueue a refresh job; `SearchSchedule` rebuilds the projection at startup and reconciles it nightly at 04:00 UTC.
- **Activity (SRCH-35).** The projection also holds `LastActiveOn` and `ActivityAudience` (the candidate's last-seen audience). `SearchActivityRefresher` fills them from `IMemberActivityReader` (Identity) and `IActivityVisibilityReader` (PrivacySafety): hourly at :05 for members active in the last two hours, read in pages of at most 500 ids, oldest first, each page starting one tick after the newest member of the page before (an overlapping window, so no state is kept; it only sets values, so two runners are safe), for the subject of every `PrivacyPreferencesChanged` event (`SearchPrivacySafetySubscriber`), and whenever a projection row is created or refreshed (`CandidateProjectionBuilder` fills activity and audience in the same save, so a newly published member is not blank until the hourly run; this also covers every owner in the startup rebuild and nightly reconcile). Filter `ACTIVITY_LAST_ACTIVE` (section Activity, 7/30/90 days, Equals, not advanced) matches `LastActiveOn >= today - days`; in member contexts only candidates sharing with Everyone or Members count, and unknown never matches. Staff searches ignore the audience. Cards carry `activityBand` (`ActiveThisWeek` 0-7 days, `ActiveThisMonth` 8-30), never a timestamp; a Connections audience shows it only when `IInterestConnectionReader` says the pair is connected (`ActivityBandResolver`, page items only).
- **Fields.** `SearchFieldCatalogue` defines 36 fields in 10 sections with data type, operators, options, limits and flags (advanced, sensitive, staff-only, enabled by default). `SearchFieldSetting` overrides per Platform, Tenant and Branch resolve through `SearchFieldConfigurationRules`; `SearchFieldGuardrails` let lower levels only narrow, and only the platform can switch on default-off fields (caste, income, horoscope).
- **Planning.** `SearchPlanner` normalises and validates filters (`SearchFilterValidation`, `SearchContradictionRules`), applies the `ADVANCED_SEARCH` feature gate, and for Preference or Combined mode turns the active preference version (`IMatchPreferenceSource`) into filters (`PreferenceSearchFilters`).
- **Gender default (SRCH-34).** In every member context (member, delegate, matchmaker for a member, saved-search alert) and every mode, `SearchGenderRules` adds `GENDER = opposite of the member's published gender` as a system filter (`isSystem` in `appliedFilters`). A manual gender filter with the same value is accepted and merged; a different one is refused with `search.gender_locked` (saved searches stored before the fix drop it and log). A member whose profile has no Male or Female gender gets `search.gender_required`. `GET .../filters` marks GENDER as `isLocked` with `lockedValues`, and `CandidateSearchPanel` shows it read-only. Staff searches (`/api/search/staff`) have no default.
- **Contacted profiles (SRCH-36).** `CandidateExclusionReader` reads `IInterestHistoryReader.ListContactedCounterpartsAsync` (Interest: open, accepted or declined requests in either direction) once per member search. `excludeContacted` (request and saved search, column `SavedSearches.ExcludeContacted`, default on) defaults to on for members and delegates and off for matchmakers (`ContactedExclusionRules`); it is ignored without a member context. When on, the ids join the excluded list before paging; when off, cards carry `isContacted`. Withheld subjects (PrivacySafety) stay excluded either way, and alerts use the stored option.
- **Execution.** `CandidateFinder` builds expression-tree predicates from the catalogue (`CandidatePredicates`: AND across filters, OR within one, optional unknown values), excludes the member and blocks in both directions (`IMemberBlockReader`, PrivacySafety), keeps members to discoverable candidates and staff to their scope, sorts stably and pages (20 by default, 50 max, first 1,000 results). Compatibility sorting and scores come from `IMatchScoreReader` (Matching) and degrade gracefully. `CandidateEligibilityChecker` re-checks status when results are returned. Every run is stored as a `SearchExecution`.
- **Saved searches and alerts.** Up to 20 open saved searches per member; `SavedSearchAlertRunner` (03:15 UTC) sends an in-app `search.new_matches` notification for new candidates of daily or weekly searches. History older than 90 days is purged at 03:45 UTC.
- **Access.** `SearchContextResolver` decides the actor: the member (own published profile required), a delegate with profile access, a matchmaker covering the member (`SEARCH.MATCHMAKER.EXECUTE`), or staff searching their scope (`SEARCH.TENANT.EXECUTE`). Other `SEARCH.*` permissions guard saved searches, history, configuration, audit and index rebuilds for staff.

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Search.Domain` | `Entities/`, `Enums/`, `Values/`, `Rules/` (catalogue, validation, predicates, configuration rules), `Repositories/` | SharedKernel |
| `Matrimony.Search.Models` | `ValueObjects/` (`SavedSearchStatistics`) | none |
| `Matrimony.Search.DTOs` | `Requests/`, `Responses/` | none |
| `Matrimony.Search.BusinessLogicServices` | `Interfaces/`, `Services/` (services, jobs, subscribers, `SearchSchedule`), `Helpers/`, `Mappers/`, `SearchBusinessLogicRegistration` | Domain, Models, DTOs, Integrations.Abstractions |
| `Matrimony.Search.Infrastructure` | `Persistence/SearchDbContext` (schema `search`), `Configurations/`, `Conversions/`, `Migrations/`, `Querying/`, `Repositories/`, `SearchInfrastructureRegistration` | Domain, DataLayer |
| `Matrimony.Search.Api` | `Endpoints/`, `Helpers/` (`SearchTargets`), `SearchApiRegistration` | Endpoints, BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Search.Mcp` | `Tools/`, `SearchMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

## REST endpoints

The same workspace routes exist under `/api/search/me` (signed in), `/api/search/members/{memberUserId}` (`SEARCH.MATCHMAKER.EXECUTE` or member access) and, for search only, `/api/search/staff` (`SEARCH.TENANT.EXECUTE`).

| Method | Route (relative to the workspace) | Purpose |
|--------|-----------------------------------|---------|
| GET | `/filters` | Filters in effect for the caller, with upgrade flags |
| GET | `/filters/{fieldCode}/options` | Fixed options or suggestions (never for sensitive fields) |
| POST | `/validate` | List every filter issue without searching |
| POST | `/execute` | Run a search |
| GET, POST | `/saved` | List or create saved searches |
| GET, PUT, DELETE | `/saved/{id}` | Read, change or archive a saved search |
| POST | `/saved/{id}/pause`, `/resume`, `/execute` | Alerts on/off, run |
| GET, DELETE | `/history`, `/history/{id}` | List, remove or clear history |

| Method | Route | Permission |
|--------|-------|------------|
| GET | `/api/search/configuration/fields?tenantId&branchId` | `SEARCH.CONFIG.VIEW` |
| GET, PUT | `/api/search/configuration/{scope}?scopeId` | `SEARCH.CONFIG.VIEW` / `SEARCH.CONFIG.PUBLISH` |
| GET | `/api/search/configuration/{scope}/revisions?scopeId` | `SEARCH.CONFIG.VIEW` |
| GET | `/api/search/index/health` | `SEARCH.CONFIG.VIEW` |
| POST | `/api/search/index/rebuild` | `SEARCH.INDEX.REBUILD` |
| GET | `/api/search/statistics` | Staff |

Errors: `search.forbidden` 403, `search.saved_not_found` and `search.history_not_found` 404, every other `search.*` code 400.

## MCP tools

| Tool | Read-only | Service method |
|------|-----------|----------------|
| `search_list_fields` | Yes | `ISearchConfigurationService.ListEffectiveFieldsAsync` |
| `search_read_index_health` | Yes | `ISearchIndexService.ReadHealthAsync` |
| `search_rebuild_index` | No | `ISearchIndexService.RebuildAsync` |
| `search_calculate_statistics` | Yes | `ISavedSearchService.CalculateStatisticsAsync` |

## Portals

- Public Portal: Search screen (`CandidateSearchPanel` from `@matrimony/ui` with Search, Saved and History tabs, plus interest and shortlist actions on every card).
- Data Entry Portal: member editor tab "Search for member".
- Metadata Portal: Search filters screen (scope overrides, revisions, index health and rebuild).

## Tests

`tests/Matrimony.Search.Tests`: gender default and lock (`SearchGenderRules`, `SearchPlanner` in every mode and actor kind), contacted exclusion (`ContactedExclusionRules`, `CandidateExclusionReader` with fakes), activity (`ActivityBandRules`, the activity predicate per audience and context, `SearchActivityRefresher`, `ActivityBandResolver`, `SearchPrivacySafetySubscriber`), validation, contradictions, predicates (AND/OR, unknown values, inclusive age bounds, discoverability), preference conversion, configuration guardrails, paging and saved-search rules.
