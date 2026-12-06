# Preferences brick: gaps

This file compares the detailed specification `docs/specs/04-preferences.md` ("Brick 04 — Preferences: Detailed Functional & Technical Requirements", stories PREF-01 to PREF-27, acceptance PR-001 to PR-030) with the code in `src/Bricks/04.Preferences`, `tests/Matrimony.Preferences.Tests`, `packages/api-client`, `packages/ui` and the three portals. The detailed stories live in `jira/plan/backlog/09-preferences.json` (epic EPIC-12).

Project adaptations (`docs/specs/00-platform-baseline.md`, CLAUDE.md wins): .NET 10, SQL Server (JSON in `nvarchar(max)` instead of `jsonb`), routes under `/api/preferences` instead of `/api/v1/preferences`, Expo/React Native instead of React web.

Last reviewed: 2026-12-06. Every item below was checked in the code. Statements from earlier versions of this file that the code doesn't support were corrected.

**Overall coverage: about 70%.** The core domain, lifecycle, versioning, validation, configuration hierarchy, audit, outbox and the member and staff editors are built. The main missing pieces are the matchmaker exception workflow, custom criteria, the lookup taxonomy, section configuration, configuration draft and publish, rate limits, tenant isolation at the data level, the step wizard, template and admin screens, and automated integration tests.

## Decisions taken (section 14 of the spec)

| # | Decision | What the code does |
|---|----------|--------------------|
| 1 | One active set per member | `PartnerPreference` is the spec's PreferenceSet. There is one row per owner, with a unique index on `OwnerUserId`, and a second create returns 409 `preferences.already_exists`. |
| 2 | Modes are configurable per field | Each catalogue field lists its allowed modes. Lower levels may only narrow that list (`PreferenceFieldGuardrails`). |
| 3 | Matchmakers relax criteria only through an approved exception | Staff edits to non-negotiable criteria are refused (`PreferenceNegotiationRules`). The exception workflow itself is not built (PREF-23). |
| 4 | Missing candidate data is configurable per criterion | `UnknownDataPolicy` is set per catalogue field and published to Matching as `MatchUnknownPolicy`. |
| 5 | Configuration goes Platform → Tenant → Branch | `PreferenceFieldSetting` plus guardrails. |
| 6 | Only approved custom criteria | Custom criteria are not built (PREF-12). |
| 7 | Horoscope is optional and off by default | All six horoscope fields have `IsEnabledByDefault = false`. |
| 8 | A version becomes active only by explicit activation | Saving changes only the draft, and `POST .../activate` publishes. **Exception:** the Public Portal profile wizard saves and then activates in one step with `confirmExclusions = true` (see Risks). |

## Risks: where the code contradicts the spec

1. **The profile wizard skips the exclusion confirmation (spec 4.6, 8; PR-012).**
   - `apps/public-portal/src/helpers/saveAndActivatePreferences.ts` calls `preferencesApi.activateMine()`, which is `mine.activate(true)` in `packages/api-client/src/apis/preferencesApi.ts`.
   - Every wizard save therefore publishes a new version and pre-confirms any growth in exclusions. The member is never shown the confirmation that the spec requires.
   - `PreferenceManagementPanel` handles this correctly through `runActivation`.
2. **MCP exposes sensitive criteria without authorization (spec 9, 10.1).**
   - `preferences_find_for_user` (`Matrimony.Preferences.Mcp/Tools/PreferencesTools.cs`) calls `FindMineAsync`, which builds a `System` actor.
   - `PreferenceAccessGuard.CanAsync` allows `System` (`_ => true`), and `SeesSensitiveAsync` doesn't redact for non-staff actors.
   - Any MCP caller therefore gets religion, caste and gotra criteria for any user. `preferences_list` also lists every tenant's sets. The MCP host has no authentication yet.
3. **Clients never send `If-Match` (PR-027).**
   - The server checks `Revision` when `If-Match` is present (`PreferenceHttpExtensions.ReadExpectedRevision`, `PreferenceLoader`), and the database `RowVersion` catches overlapping saves (`PreferenceUnitOfWork` maps them to 409).
   - However, `createPreferenceWorkspaceApi.ts` never sends `If-Match`. Two editors working from stale forms each save successfully, and the last write wins per criterion. The spec asks for a conflict.
4. **Statistics and listing aren't scoped by tenant (spec 9, 10.1.8).**
   - `GET /api/preferences/statistics` (policy `Staff`) counts every tenant's sets.
   - `GET /api/preferences` loads every set and then filters by staff scope one row at a time (`PreferenceScopeFilter`), which is also slow (N+1 placement reads).
5. **Edits don't check member eligibility (spec 3.1A, 4.1).**
   - `PreferenceEligibilityGuard` runs on create, activate and resume, but not on criteria writes (`PreferenceCriteriaWriter`).
   - A Suspended or Closed member's draft can still be edited, although the error text says it can't.
6. **Free-text lookups are accepted for taxonomy fields (spec 3.2B, 4.2; PR-006).**
   - `COMMUNITY`, `SUB_COMMUNITY`, `CASTE`, `SUB_CASTE`, `GOTRA`, `SPECIALIZATION`, `OCCUPATION`, `INDUSTRY`, `PREFERRED_REGION`, `HOBBIES` and `LIFESTYLE_VALUES` have empty option lists in `PreferenceFieldCatalogue`, so any code of 100 characters or fewer is accepted.
   - Matching then compares against unvalidated codes.

## Coverage by spec section

### 3. Entities

| Spec entity | Status | Evidence / gap |
|-------------|--------|----------------|
| PreferenceSet | Done | `Domain/Entities/PartnerPreference.cs`: number, name, description, status, primary flag, effective dates, `LastConfirmedOn`, current version, `Revision` plus `RowVersion` (convention), audit and soft delete (`AuditableEntity`). `ProfileId` is taken from `IProfileReferenceReader` when the set is created (`PreferenceEligibilityGuard.RequireProfileIdAsync`). `CurrentVersionNumber` is kept instead of `CurrentVersionId`. |
| PreferenceVersion | Done | `Domain/Entities/PreferenceVersion.cs`: immutable snapshot, change type, summary, status Published/Superseded, unique `(PreferenceSetId, VersionNumber)` (`PreferenceVersionConfiguration`). There is no Draft version row, because the draft lives on the set. The spec allows this (3.4 note). |
| PreferenceCriterion | Done (as JSON) | `Domain/Values/PreferenceCriterion.cs` has every spec property except per-row timestamps. It is stored as JSON (`DraftCriteria`, `PublishedCriteria`, version `Criteria`). Weight is dropped for non-scored modes (`PreferenceCriterionNormalizer`). |
| PreferenceCriterionOption | Not planned | Values are kept inside the criterion JSON, and duplicates are removed by `CleanDistinct`. |
| PreferenceFieldDefinition | Done (in code) | `Domain/Rules/PreferenceFieldCatalogue.cs` defines 52 fields in 8 sections with data type, operators, modes, sensitivity, searchable, scorable, unknown policy, limits, options and parent code. It is a static catalogue, not a table, so there is no runtime "manage supported fields" (6.8). |
| PreferenceFieldConfiguration | Partial | `PreferenceFieldSetting` has label, help, placeholder, order, visible, enabled, required, searchable, scorable, modes, operators, default mode, minimum, maximum and configuration version. There are no `EffectiveFrom`/`EffectiveTo` dates. |
| PreferenceChangeAudit | Done | `PreferenceChangeAudit` stores the version number, field, old and new value, source, actor, reason and correlation id, with an index `(PreferenceSetId, ChangedOn)`. Values are redacted for staff without `PREFERENCE.SENSITIVE.VIEW`. No retention policy is applied. |
| PreferenceTemplate | Done | `PreferenceTemplate`: Platform and Tenant scope, criteria, publish, active flag. |
| PreferenceSectionConfiguration | Missing | Sections are fixed in `PreferenceSectionCatalogue` (labels, weights, order, required flag). |
| Matchmaker exception (4.9) | Missing | Owned by Matchmaker or Matching. No contract exists yet. |

### 3.2 Field catalogue

| Section | Status | Notes |
|---------|--------|-------|
| A Basic | Partial | All 6 codes are present. Age is calculated from date of birth by Matching. Height is stored in cm, but the UI has no feet and inches (PREF-04). |
| B Religion & community | Partial | All 7 codes are present and sensitive. The parent field must be present (`PreferenceConflictDetection.ListMissingParents`), but child values aren't checked against the parent's values, and community, caste and gotra have no option lists (PREF-05). There is no `ANY` value; `IsNoPreference` covers it. |
| C Education | Partial | All 5 codes are present. The `EducationLevels` list is ordered, but no rank comparison is published to Matching (PREF-06). |
| D Career & income | Partial | All 8 codes are present. Income requires a currency (`PreferenceValueChecks.FindUnitProblem`). There's no exchange-rate source or `NOT_DISCLOSED` option, and Matching doesn't use income (PREF-07). |
| E Location | Partial | All 8 codes are present. Radius is Geo and off by default, with no geocoding. Relocation doesn't relax city matching in Matching (PREF-08). |
| F Lifestyle | Done | All 7 codes are present. Undisclosed values pass. |
| G Family | Done | All 5 codes are present. `FAMILY_DESCRIPTION` is a note that is never searchable. |
| H Horoscope | Done | All 6 codes are present and off by default. Compatibility is left to Matching. |
| I Custom | Missing | PREF-12. |

### 4. Business rules

| Rule | Status | Evidence |
|------|--------|----------|
| 4.1 Creation: member and profile exist, permission, starts as Draft, refused for ineligible members, actor recorded | Done | `PreferenceCreator`, `PreferenceEligibilityGuard`, "Created" audit row and `PreferenceSetCreated` event. The source channel isn't recorded beyond `ChangeSource`. |
| 4.1 Template as a starting point never overwrites | Done | `PreferenceMatchRules.MergeTemplate` adds missing fields only (test `TemplateNeverOverwritesExistingField`). |
| 4.2 Update: server validation, disabled fields refused, operators, data type, lookups, range, no overwrite of unrelated criteria, conflict on concurrency | Partial | `PreferenceChangeRules`, `PreferenceCriterionValidation`, `PreferenceValueChecks`, and a per-criterion diff (`PreferenceCriteriaDiff`). Lookups are only strict where options exist (Risk 6). Concurrency is only fully enforced when `If-Match` is sent (Risk 3). |
| 4.3 Lifecycle | Done | `PreferenceLifecycle`, `PartnerPreference.IsInEffect` (end date checked on every read), `PreferenceExpiryRunner` at 00:30 UTC, restore returns Paused, and archiving keeps history. |
| 4.4 Ranges and platform limits | Done | `PreferenceValueChecks.ListRangeProblems`, guardrails for tenant limits. |
| 4.5 Multiple values, duplicates removed, IN and NOT_IN meaning | Done | Normalizer plus Matching evaluators. |
| 4.6 Must-have explicit, unknown policy, confirm wider exclusions | Partial | `PreferenceExclusionGrowth` and `confirmExclusions` exist, but the wizard skips the confirmation (Risk 1). |
| 4.7 and 4.8 Preferred and excluded; must-have plus excluded conflict | Done | `PreferenceConflictDetection` (`must_have_excluded`, `impossible_must_haves`, `duplicate_criterion`). |
| 4.9 Negotiable criteria and matchmaker exceptions | Partial | Staff can't change non-negotiable criteria (`PreferenceNegotiationRules`, tests). The exception request and approval flow is missing (PR-017, PR-018). |
| 4.10 Unknown data policy | Partial | Fail, Pass, Ignore and Review are published. Review has no manual-review flag in Matching (PREF-22). |
| 4.11 Completeness | Done | `PreferenceCompletion` with spec weights. Optional sections never lower it, and No preference counts as an answer (tests). |
| 4.12 Conflict detection | Partial | Must-have against excluded, impossible must-haves, and missing parent are detected. A sub-community belonging to another community isn't, and neither is a retired lookup value. |
| 7.6 Configuration validation and compatibility check | Partial | `PreferenceConfigurationValidator` and guardrails. There's no compatibility check or controlled migration for existing member values; values are kept and ignored (PR-023). |

### 5. Integration

| Item | Status | Evidence |
|------|--------|----------|
| 5.1 Search uses the active version | Done | Search `SearchPlanner` reads `IMatchPreferenceSource` (`PreferenceMatchSource`, in-effect sets only). |
| 5.2 Matching gets mode, operator, weight, priority and unknown policy | Partial | `PreferenceMatchSnapshotMapper` publishes `MatchCriterion`s and `VersionNumber`. Recommendations still use the older dimension scorer and don't store the preference version (Matching MAT-23, PREF-22). |
| 5.3 Events through the outbox | Partial | `PreferenceEventWriter` writes to `PreferenceOutboxMessages` in the same save as the state change. `PreferenceOutboxDispatcher` sends them on commit and in an hourly sweep, with a maximum attempt count. All 10 spec events plus `PreferenceSetRestored` are written. Gaps: payloads have no `TenantId` and a version number instead of a `VersionId`. Only Onboarding subscribes; Search and Matching pull instead of subscribing (PR-028). A failure in one subscriber re-delivers the event to every subscriber. |

### 6. Frontend

| Item | Status | Evidence |
|------|--------|----------|
| Member editor: overview, criteria by section, versions, history, activate, pause, archive, confirm | Done | `packages/ui/src/components/preferences/*` (`PreferenceManagementPanel`, `PreferenceOverviewPanel`, `PreferenceCriteriaPanel`, `PreferenceFieldEditor`, `PreferenceVersionsPanel`, `PreferenceHistoryPanel`), `apps/public-portal/src/app/preferences.tsx`. The mode selector shows only the allowed modes, with explanations (`preferenceModeHints`). |
| 6.3 Step wizard with a review step | Partial | The profile wizard has one preferences step that uses the flat contract and auto-activates. There's no 10-step preference wizard (PREF-24). |
| 6.6 Dependent lookups, schema validation, If-Match conflict message | Missing | No dependent religion → community → sub-community lookups, no client-side schemas, no `If-Match`. |
| 6.7 Matchmaker screens | Partial | Data Entry `EditorBody.tsx` embeds the panel for any member in scope. There's no separate must-have and negotiable view, no exception request and no consultation notes (PREF-23). |
| 6.8 Admin | Partial | Metadata Portal `preference-fields.tsx` (field overrides per scope, revision history). Missing: section configuration, template management, preview, field management. `apps/metadata-portal/src/app/preferences.tsx` is a different feature (user preference profiles in the Admin brick). Templates have an API (`preferenceConfigurationApi.listTemplates`, `applyTemplate`), but no screen or picker uses it (PREF-19, PREF-25). |
| 8.6 Lookup APIs | Missing | Options are hard-coded in `PreferenceOptionLists` and served through `/configuration`. There's no shared lookup service. |

### 8. API (under `/api/preferences/me` and `/api/preferences/members/{memberUserId}`; the set is addressed by member, not by set id)

| Spec endpoint group | Status | Evidence |
|---------------------|--------|----------|
| 8.1 Set: create, get, metadata, activate, pause, archive, restore, confirm, history | Done | `PreferenceWorkspaceEndpoints`: `POST /`, `GET /`, `PUT /settings`, `/activate`, `/pause`, `/archive`, `/restore`, `/confirm`, `/history`. There's no separate `/overview`; `GET /` returns the completion and evaluation. |
| 8.2 Criteria: add, update, delete, bulk, validate, summary | Done | `/criteria`, `/criteria/{id}`, `/criteria/bulk` (validated as a whole before saving), `/validate`, `/summary`. `GET /criteria` is covered by `GET /`. |
| 8.3 Versions | Done | `/versions`, `/versions/{n}`, `/versions/{n}/restore`, `/active-version`. |
| 8.4 Templates | Done | `PreferenceTemplateEndpoints` plus the workspace route `/templates/{id}/apply`. |
| 8.5 Configuration | Partial | `/configuration/fields`, `/configuration/sections`, `GET` and `PUT /configuration/{scope}` (each `PUT` publishes a revision at once). Missing: `/configuration/fields/{code}`, custom fields, a separate draft and `/publish`. `PREFERENCE.CONFIG.PUBLISH` is unused. |
| MCP | Partial | Read-only tools only (`preferences_list`, `preferences_find_for_user`, `preferences_list_effective_fields`, `preferences_calculate_statistics`), with no access check (Risk 2). |

### 9 and 10. Permissions and security

| Item | Status | Evidence |
|------|--------|----------|
| 18 permission codes seeded and granted | Done | `Identity.Domain/Catalogue/PermissionCatalogue.cs`, `RoleCatalogue.cs`, `Domain/Rules/PreferencePermissions.cs`. |
| Per-operation checks | Partial | View, create, update, activate, pause, archive, history and version restore are checked (`PreferenceAccessGuard.EnsureAsync`). Restore uses `ARCHIVE`. `MATCHMAKER.VIEW`, `MATCHMAKER.EDIT`, `OVERRIDE.REQUEST`, `DELETE`, `CONFIG.PUBLISH` and `TEMPLATE.VIEW` are never checked. |
| Delegates need an active grant | Done | `IMemberAccessReader.CanActForAsync(..., MemberAccessArea.Profile)`, checked on every request. |
| Matchmakers see assigned members only | Partial | "Assigned" means inside the staff branch scope (`PreferenceStaffScope`) until the Matchmaker brick has assignments. |
| Sensitive criteria need a permission | Done | `SeesSensitiveAsync` redacts the set, summary, versions and history. MCP is the exception (Risk 2). |
| Preferences aren't public | Done | `/shared/{ownerUserId}` returns only non-sensitive published criteria, and only when visibility is Registered. |
| Tenant isolation | Partial | Through staff scope and placement only. `PartnerPreference` isn't `ITenantScoped`, and statistics and MCP aren't scoped (Risk 4). |
| Rate limits on configuration and bulk endpoints | Missing | No rate limiter anywhere in the host. |
| Configuration cache | Missing | `PreferenceFieldResolver` reads the settings tables on every request. `ICacheStore` isn't used. |

### 11. Acceptance criteria

| ID | Status | Evidence |
|----|--------|----------|
| PR-001 | Done | `NewSetIsDraft` |
| PR-002 | Done | `preferences.already_exists` → 409 (no automated test) |
| PR-003, PR-004 | Done | `AcceptsValidAgeRange`, `RejectsMinimumAgeAboveMaximum` |
| PR-005 | Done | Multi-value codes (no dedicated test) |
| PR-006 | Partial | `RejectsUnknownLookupOption` for strict fields only (Risk 6) |
| PR-007, PR-008, PR-009 | Done | Modes are stored and published (`PublishesModesOperatorsAndUnknownPolicies`, `PublishesExclusionsToMatching`) |
| PR-010 | Done | `BlocksActivationWhenConflicting` |
| PR-011 | Done | Drafts save with optional sections incomplete (completion tests) |
| PR-012 | Done | `ActivationPublishesFirstVersion` |
| PR-013 | Done | `EditingActiveSetKeepsPublishedVersion` |
| PR-014 | Done | `PausedSetIsNotInEffect` |
| PR-015 | Done | Version restore copies into the draft (no automated test) |
| PR-016 | Partial | `StaffCannotChangeNonNegotiableCriterion`. Staff scope isn't a real assignment. |
| PR-017, PR-018 | Missing | No exception workflow |
| PR-019 | Partial | Policy published. Review isn't flagged. |
| PR-020 | Done | `TenantLabelIsApplied` |
| PR-021 | Done | `PlatformFieldCannotBeTurnedOff`, `BranchCannotTurnOnWhatTenantTurnedOff` |
| PR-022 | Done | Disabled fields refuse changes (`RejectsHoroscopeCriteriaWhileTurnedOff`) |
| PR-023 | Done | The value is kept, a warning is shown and it isn't published (`PreferenceEvaluator`) |
| PR-024 | Done | Audit rows plus versions (`DiffListsAddedChangedAndRemoved`) |
| PR-025 | Partial | Enforced in the API. MCP is open (Risk 2). |
| PR-026 | Partial | Staff scope only. No test. |
| PR-027 | Partial | `StaleRevisionIsRejected`. Clients don't send `If-Match` (Risk 3). |
| PR-028 | Partial | Events are written. Search and Matching pull rather than subscribe. |
| PR-029 | Done | `SetPastEndDateIsNotInEffectEvenBeforeExpiryJob` plus the expiry job |
| PR-030 | Done | `AcceptsExplicitNoPreference`, `CountsNoPreferenceAsAnswered` |

Tests: 42 unit tests in 8 files under `tests/Matrimony.Preferences.Tests`. There are no integration, API, authorization or tenant-isolation tests, and none of the additional edge cases in section 11 is covered (duplicate event delivery, delegation expiring during an edit, configuration changing while a form is open). The "32-step end-to-end script" mentioned in the earlier version of this file isn't in the repository.

## Gaps by priority

### P0

| Gap | Story / acceptance |
|-----|--------------------|
| The profile wizard auto-activates with `confirmExclusions = true`. It should save the draft and send the member to explicit activation or confirmation. | PREF-16, PREF-24, PR-012, spec 4.6 |
| MCP `preferences_find_for_user` and `preferences_list` bypass access, redaction and tenant scope. | PREF-26, PR-025, PR-026 |
| Tenant isolation at the data level: no `ITenantScoped` on `PartnerPreference`, unscoped statistics, and the N+1 scope filter on listing. | PREF-26, PR-026 |
| Clients don't send `If-Match`, so stale editors overwrite each other. | PREF-26, PR-027 |
| Integration and API tests for authorization, tenant isolation, concurrency, the outbox and the edge cases in section 11, run in CI. | PREF-27 |
| A step-by-step member wizard (10 steps, review and activate, skip optional sections) built on the criteria API instead of the flat contract. | PREF-24 |
| Matching doesn't store the preference version on recommendations, doesn't use weight and priority in the recommendation score, and doesn't flag the Review unknown policy. | PREF-22, PR-019 |
| Criteria edits don't check member eligibility. | PREF-02, spec 4.1 |

### P1

| Gap | Story / acceptance |
|-----|--------------------|
| Matchmaker exception request and member approval through a SharedKernel contract owned by Matchmaker or Matching. Enforce `PREFERENCE.MATCHMAKER.*` and `OVERRIDE.REQUEST`, use real assignments, and keep consultation notes separate. | PREF-23, PR-016, PR-017, PR-018 |
| A lookup taxonomy shared with Profile: validate community, caste and sub-community against their parent values, add option lists for occupation, industry and specialization, and dependent lookups in the UI. | PREF-05, PR-006, spec 4.12, 8.6 |
| Education rank comparison published to Matching. | PREF-06 |
| Income exchange-rate source and `NOT_DISCLOSED`; Matching to use income. | PREF-07 |
| Radius with geocoding; relocation relaxing city matching. | PREF-08 |
| Height in feet and inches in the UI. | PREF-04 |
| `PreferenceSectionConfiguration` (order, visibility, required for activation per scope). | PREF-17 |
| Configuration draft and publish with effective dates, `PREFERENCE.CONFIG.PUBLISH`, a compatibility check for existing values, and caching through `ICacheStore` with invalidation on publish. | PREF-17, PREF-18, spec 7.4, 7.6 |
| Event payloads: add `TenantId` and a version id. Search and Matching should subscribe to version, pause and expiry events, and failed subscribers should be retried one by one instead of re-delivering to all. | PREF-21, PREF-22, PR-028 |
| Rate limits on configuration and bulk endpoints. | PREF-26 |
| Unused permissions (`DELETE`, `TEMPLATE.VIEW`) and a deletion-request flow. | PREF-26 |

### P2

| Gap | Story / acceptance |
|-----|--------------------|
| Tenant custom criteria (declared type, operators, modes, privacy, tenant scope, configuration version). | PREF-12 |
| Template management screen and a template picker in the editor. | PREF-19, PREF-25 |
| Admin: field management, section configuration, member-form preview. | PREF-25 |
| Retention policy for audit snapshots. | PREF-20, spec 10.1.12 |
| Field-level history: `PartnerPreference` isn't `IChangeTracked`, so Data Entry "Edited" markers don't cover preferences, and old Admin history rows for preferences can't be reverted. | — |
| `PreferenceCriterionOption` table: not planned; values stay in the criterion JSON. | PREF-01 |
