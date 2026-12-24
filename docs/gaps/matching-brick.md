# Matching brick: gaps

This file compares the specification "06. Matching — Detailed Functional & Technical Requirements" (`docs/specs/06-matching.md`) with the code in `src/Bricks/06.Matching`, `tests/Matrimony.Matching.Tests`, `packages/api-client` and the portal screens. The stories are MAT-01 to MAT-34 in `jira/plan/backlog/10-matching.json` (epic EPIC-13). The acceptance criteria are MAT-001 to MAT-040 (spec section 15).

Last reviewed: 2026-12-05. Every row below was checked against the code, not only against earlier docs.

**Overall coverage: about 25-30% of the spec.**
- The pure evaluation engine (sections 3 to 5) is mostly done and unit-tested.
- Persistence, APIs, versioning, recalculation, security, frontend and audit for that engine (sections 6 to 14) are almost entirely missing.
- What members and staff use today is the older dimension scorer. It contradicts several spec rules (see "Risky contradictions").

## Two engines today

| Engine | Where | Used by |
|--------|-------|---------|
| Dimension scorer (before this spec) | `Matrimony.Matching.Domain/Rules` (`MustHaveFilter`, `CompatibilityScorer`, `DimensionChecks`, `IncomeBands`, `HoroscopeCompatibility`) | Daily recommendations (`RecommendationBuilder`), `IMatchScoreReader` (`MatchScoreReader`, used by Search and Shortlist comparison) |
| Criterion evaluator (this spec, algorithm `1.0.0`) | `Matrimony.Matching.Domain/Evaluation` (`MatchPairEvaluator`, `DirectionalEvaluator`, `CriterionEvaluatorRegistry`, `ScoreCalculator`, `EligibilityRules`, `MutualCompatibility`) | Unit tests only. No service, endpoint, MCP tool, table or screen calls it. |

## Decisions taken (section 19 and project adaptations)

| Decision | What the code does |
|----------|--------------------|
| Weighted rule-based scoring | `ScoreCalculator`: S = Σ(weight × result) / Σ weight of evaluated Preferred criteria |
| Both directions calculated independently | `MatchPairEvaluator` runs `DirectionalEvaluator` once per member, each with that member's own published criteria |
| Mutual score = geometric mean | `ScoreCalculator.CombineMutually`. It runs only when both directions are Completed and neither direction is Not Eligible |
| Must Have and Excluded are hard gates | `EligibilityRules`. Eligibility is separate from the score |
| Acceptable gives no bonus | `CriterionResult.IsScored` is true for Preferred only. Missing data under Requires Review asks for a review |
| Unknown values are configurable | `MatchUnknownPolicy` (SharedKernel): Neutral, AsMismatch (score 0, `CriterionResultFactory`), RequiresReview, Exclude. An exclusion is never applied on missing data |
| Coverage is separate from the score | `DirectionalMatch.Coverage`. The status is Incomplete below the algorithm's minimum coverage (50% in 1.0.0) |
| Infrastructure | SQL Server, schema `matching` (project decision, not PostgreSQL). Routes `/api/matching/...` without `/v1`. Expo or React Native portals, not React web |
| Synchronous evaluators | `ICriterionEvaluator.Evaluate` is synchronous because evaluators are pure in-memory rules. Data loading stays async in the services |

## Done (verified in code)

- **Contracts (MAT-04 partial, MAT-05):**
  - `SharedKernel/Matching/MatchCriterion` carries mode, operator, values, range, weight and `MatchUnknownPolicy` on `MatchPreferenceSnapshot`.
  - Preferences fills it from the published version.
  - `MatchProfileSnapshot.VersionNumber` carries the profile version.
  - Age is computed from the date of birth on every read (`ProfileMatchSource`, `MemberProfile.CalculateAge`), not stored.
- **Evaluator framework (MAT-06):**
  - `CriterionEvaluatorRegistry`, keyed by evaluator type.
  - `ICriterionEvaluator` has a `Version`.
  - `MatchingAlgorithmCatalogue.Initial` lists 16 fields with category, evaluator, weight, partial tolerance and sensitivity.
- **Evaluators (MAT-07 partial, MAT-08, MAT-10 partial):**
  - `NumericRangeEvaluator`: age and height, with partial tolerance.
  - `LookupEvaluator`: In, NotIn, Equals and NotEquals.
  - `EducationLevelEvaluator` with `EducationLevels`.
  - `LocationEvaluator`: exact city gives a match; the same preferred state gives a partial match.
  - A partial result on a hard condition is hardened to a mismatch.
- **Outcomes and missing data (MAT-11, section 3.3, 3.4):**
  - All eight outcomes exist in `Enums/CriterionOutcome`.
  - `DisclosureRules` keeps Not Disclosed apart from Unknown.
  - Disabled, informational and unsupported fields are Not Evaluated (`CriterionEvaluatorRegistry`).
- **Eligibility, score, coverage, directional, mutual (MAT-12 to MAT-16):**
  - `EligibilityRules`, `ScoreCalculator` (a zero applicable weight gives a null score and the status `NotEnoughData`), `DirectionalEvaluator`, `MutualCompatibility`, `MatchPairKey` (canonical pair) and `ScoreBands`.
- **Result shape (in memory only):**
  - `DirectionalMatch` records the preference and profile versions, the algorithm version, the calculation time, the reasons and the criterion results.
  - `MatchBreakdown` gives matched, partial, unmatched and unknown counts.
  - `ReasonCodes` holds structured codes.
- **Unit tests:**
  - `DirectionalEvaluatorTests` (13 tests) and `MutualCompatibilityTests` (6 tests) cover MAT-004 to MAT-014 and MAT-019 to MAT-023, plus the worked examples in sections 4.1 and 5.3.
  - The old engine has its own tests: `CompatibilityScorerTests`, `MustHaveFilterTests`, `PreferenceExclusionTests`, `RecommendationBuilderTests`, `HoroscopeCompatibilityTests` and `MatchScoringRulesTests`.
- **Legacy features that work:**
  - Daily recommendations (`MatchRecommendationService`, `RecommendationBuilder`; nightly `DailyRecalculationSchedule` at 02:00 UTC, plus recalculation on read when the profile, preferences or weights changed).
  - Dismiss, and dismissed candidates are never recommended again.
  - Matchmaker Include and Exclude overrides with a note (`MatchOverride`, `MatchOverrideService`). The calculated score is stored apart from the override.
  - Platform weights, horoscope switch and daily limit (`MatchScoringSettings`, `/api/matching/weights`).
  - Screens and API client: Public Portal `apps/public-portal/src/app/matches.tsx` (`RecommendationCard`, `RecommendationReasons`), Data Entry `apps/data-entry-portal/src/app/curation.tsx` (`components/curation/*`), Metadata `apps/metadata-portal/src/app/matching.tsx` (`ScoringSettingsForm`), all through `packages/api-client/src/apis/matchingApi.ts`.

## Coverage by spec section

| Section | Status | Evidence or gap |
|---------|--------|-----------------|
| 1-2 Scope, modes | Partial | One-way, reverse and mutual exist in `Domain/Evaluation` only. Batch, matchmaker matching and re-matching on the new engine are missing |
| 3.1 Criteria categories | Partial | 16 fields in `MatchingAlgorithmCatalogue`. Missing: income, sub-community, caste, children status, employment type, industry, known languages, rashi, manglik, country, distance and custom fields. `CandidateFieldReader` has no multi-value fields |
| 3.2 Modes | Done | `EligibilityRules`, `CriterionResult.IsScored` and `IsHardCondition` |
| 3.3 Outcomes | Done | `CriterionOutcome`, `DisclosureRules`. Not Applicable is defined, but no evaluator produces it |
| 3.4 Missing-data policy | Done (new engine) / contradicted (old engine) | New engine: `EligibilityRules`, `CriterionResultFactory`. The old `MustHaveFilter.ListFailed` fails a Must Have on unknown data unless `PassWhenUnknown` is set |
| 4.1-4.3 Score, coverage | Done | `ScoreCalculator`, `DirectionalScore` |
| 4.4 Weight management | Partial | The criterion weight comes from Preferences, and the field default weight from the catalogue. No category weights (`MatchingCategoryConfiguration`), weight bounds or total-weight validation. `MatchScoringSettings` and `MatchScoringRules` validate only the old dimension weights |
| 4.5 Evaluator registry | Partial | 4 of the 5 evaluator kinds (no multi-select) |
| 4.6 Age | Partial | Computed from the date of birth on read. No configured inclusive or exclusive bounds, and no business timezone (UTC is used) |
| 4.7 Income | Missing | Not in algorithm 1.0.0. The old `IncomeBands.AreClose` compares range text with no currency normalization |
| 4.8 Location | Partial | City and state only (`LocationEvaluator`). No region hierarchy, distance or relocation |
| 4.9 Horoscope | Partial | New engine: a nakshatra lookup gated on opt-in (`CandidateFieldReader`). Old engine: Dina koota (`HoroscopeCompatibility`) plus a platform switch. Neither is versioned as a rule set |
| 4.10 Score bands | Partial | `ScoreBands` is hard-coded and not configurable or versioned |
| 5 Directional and mutual | Done (domain) | `MutualCompatibility`, `MatchPairEvaluator`. Nothing is stored ("store both directional results" is missing) |
| 6 Workflow | Missing | No request, authorization, version resolution, persistence or event steps around the engine |
| 6.1 Triggers | Partial | Only the nightly job, recalculation on read (`DailyRecommendationRefresher`, by `UpdatedOn` timestamps) and recalculation after an override. No event consumers |
| 7.1 Entities | Missing | None of `MatchingRequest`, `MatchResult`, `DirectionalMatchResult`, `MatchCriterionResult`, `MatchingAlgorithmVersion`, `MatchingCategoryConfiguration`, `MatchingFieldConfiguration`, `MatchExplanation`, `MatchingRecalculationJob` or `MatchOverrideRequest` exists. `MatchRecommendation` exists in the old shape (statuses Active and Dismissed only). `MatchCandidate` is an unused scaffold |
| 7.3 Data model decisions | Missing | `MatchRecommendationRepositoryExtensions.ReplaceForDayAsync` deletes today's active rows before it writes new ones. No history, idempotency key or canonical pair table |
| 8.1 Execution APIs | Missing | No `/evaluate*`, `/results/*`, `/members/{id}/matches` or `/validate` |
| 8.2 Recommendation APIs | Partial | `GET /recommendations`, `POST /recommendations/{candidateUserId}/dismiss` (keyed by candidate, not recommendation id), staff `GET /members/{id}/recommendations`, admin `POST /recalculate`. No detail, view, restore or refresh |
| 8.3 Algorithm configuration APIs | Missing | Only `GET/PUT /weights` for the old engine |
| 8.4 Human review APIs | Partial | `GET/POST/DELETE /overrides` apply immediately. No request, approve or reject workflow |
| 9 Frontend | Partial | Recommendation list and cards with reasons and Not interested. No mutual or directional view, coverage, eligibility badge, criterion explanation, match details, history or recommendation settings |
| 10 Configuration hierarchy and versioning | Missing | Algorithm 1.0.0 is a static class. No draft, publish or retire, immutability, tenant or branch level, or validation before publishing |
| 11 Background recalculation | Partial | Nightly job via `IBackgroundJobScheduler`. No impact-based recalculation, job records, priorities, retries, idempotency or freshness statuses |
| 12 Permissions | Missing | `MATCHING.RECOMMENDATION.VIEW` and `MATCHING.OVERRIDE.MANAGE` are seeded (`Identity.Domain/Catalogue/PermissionCatalogue.cs`) but no endpoint uses them. Endpoints use only `SignedIn`, `Staff` and `PlatformAdmin` |
| 13 Security and privacy | Missing | No block, discoverability or member-status checks. No privacy projection on recommendation cards. No sensitive-field gate. No rate limits or audit (see "Risky contradictions") |
| 14 Performance | Missing | `MatchPoolLoader` loads every published profile and every preference set on each call. No performance tests or metrics |

## Acceptance criteria (section 15)

| ID | Status | Evidence or gap |
|----|--------|-----------------|
| MAT-001, 002, 003 | Partial | Engine only (`MatchPairEvaluator`). No endpoint lets a user request it |
| MAT-004 | Done | `MutualCompatibilityTests.UsesEachMembersOwnPreferencesAndTheGeometricMean` |
| MAT-005, 006 | Done | `DirectionalEvaluatorTests.KeepsEligibilitySeparateFromAHighScore` |
| MAT-007 | Done | `RejectsCandidateWithExcludedValue`, `NeverExcludesOnUnknownDataForAnExclusion` |
| MAT-008 | Done | `ScoresWeightedPreferredCriteriaWithPartialLocation` |
| MAT-009 | Done | `AcceptableCriteriaGiveNoScoreBonus` |
| MAT-010 | Done | `InformationalAndUnsupportedCriteriaAreNotEvaluated` |
| MAT-011 | Done in code | `CriterionEvaluatorRegistry` checks `IsEnabled`. No test covers a disabled field |
| MAT-012, 013 | Done | `DistinguishesUnknownFromNotDisclosed`, `CountsUnknownAsMismatchOnlyWhenThePolicySaysSo` |
| MAT-014 | Done | `NumericRangeEvaluator` tests |
| MAT-015 | Partial | `EducationLevels` mapping is hard-coded, not an approved, configurable equivalency table |
| MAT-016 | Missing | No income evaluator and no exchange-rate socket |
| MAT-017 | Partial | Text comparison of city and state; no geographic data |
| MAT-018 | Partial | Opt-in gate and the platform switch (old engine) exist; not configurable per algorithm version |
| MAT-019 | Done | `IsDeterministicForIdenticalInputs` |
| MAT-020 | Done in code | `ScoreCalculator` returns a null score and `DirectionalEvaluator` gives `NotEnoughData`. No dedicated test |
| MAT-021, 022, 023 | Done | `MutualCompatibilityTests` |
| MAT-024, 025 | Partial | Recorded on `DirectionalMatch` in memory (`RecordsVersionsAndAlgorithm`) but never stored |
| MAT-026 | Missing | No stored algorithm versions |
| MAT-027 | Missing | `ReplaceForDayAsync` removes earlier rows; there is no result history |
| MAT-028 | Missing | No idempotency key or job table |
| MAT-029, 030 | Partial | Recalculation on read when `UpdatedOn` is newer than today's run (`DailyRecommendationRefresher`); no event-driven recalculation |
| MAT-031 | Missing | Privacy changes and blocks are not consumed or checked |
| MAT-032 | Partial | Only Published profiles enter the pool (`ProfileMatchSource.ListPublishedAsync`). Member status (`IMemberStatusReader`) and blocks (`IMemberBlockReader`) are not checked |
| MAT-033 | Partial | Members never receive another member's preferences. Recommendation cards return religion and other fields without the Profile privacy projection |
| MAT-034 | Missing | Staff endpoints have no assignment or scope check |
| MAT-035 | Missing | No `ITenantScoped` entities and no tenant or branch checks |
| MAT-036 | Partial | `ReasonCodes` exist in the new engine. Recommendations store free text in `MatchedCriteria` and `MissedCriteria` |
| MAT-037 | Done | `MatchOverride` is stored apart from the calculated score; `MatchRecommendation.Score` is never edited |
| MAT-038 | Partial | Dismissed is respected (`MemberExclusions`). Viewed is not tracked |
| MAT-039 | Done | Recommendations do not depend on notification delivery (no notification is sent at all) |
| MAT-040 | Missing | `InProcessBackgroundJobScheduler` has no job records, retries or monitoring |

## Risky contradictions in the current code

1. **Blocks and member status are ignored.**
   - `RecommendationBuilder` and `MatchScoreReader` never call `IMemberBlockReader` or `IMemberStatusReader`.
   - A blocked member, or a suspended member whose profile is still Published, can be recommended.
   - This breaks BR-06-01, MAT-031, MAT-032 and spec 13.1 (4).
2. **Matchmaker picks bypass eligibility.**
   - `RecommendationBuilder.ListMatchmakerPicks` checks only gender, so an Include override recommends a candidate who fails either member's Must Have or Excluded criteria.
   - `RecommendationBuilderTests.MatchmakerPickAppearsWithNoteEvenWhenMustHavesFail` asserts this behaviour.
   - The spec says overrides must not bypass consent or eligibility (8.4, 5.4).
3. **Unauthenticated and unscoped endpoints.**
   - The scaffold `MatchCandidateEndpoints` (`GET/POST /api/matching`, `/api/matching/{id}`, `/api/matching/statistics`) has no `RequireAuthorization`.
   - `/members/{id}/recommendations` and `/overrides` need only the `Staff` role: there is no assignment, branch or tenant scope.
   - `DELETE /overrides/{id}` deletes any override by id.
   - MCP `matching_list_recommendations` returns any member's recommendations on the unauthenticated MCP host.
4. **The old scorer invents criteria and handles unknown data wrongly.**
   - `DimensionChecks` scores Career as "has an occupation".
   - Lifestyle and family are scored as similarity to the member's own profile, and income by band text with no currency normalization.
   - None of these come from the member's preferences, which contradicts sections 3 and 4.7.
   - `MustHaveFilter` treats an unknown Must Have value as a failure, which contradicts 3.4.
5. **Sensitive data is not protected.**
   - Religion is enabled with weight 10 in algorithm 1.0.0; `IsSensitive` is only a flag, and no gate enforces it (13.2).
   - `MatchRecommendationResponse` returns religion, age and other fields without the Profile privacy projection.
   - `IMatchScoreReader` scores any candidate id the caller passes, which allows enumeration (13.4).
6. **A read deletes and rewrites data.**
   - `GET /recommendations` can run a full recalculation (load every profile, then delete and re-add today's rows).
   - That loses history (MAT-027) and is an easy load amplifier.

## Gaps

### P0

| # | Spec | Gap | Story / acceptance |
|---|------|-----|--------------------|
| 1 | 13.1, 11.5 | **Member status done in cycle 3.** Exclude blocked (both directions), suspended, closed, paused or undiscoverable members from recommendations, scores and overrides, through `IMemberBlockReader`, `IMemberStatusReader` and a discoverability contract | MAT-26; MAT-031, MAT-032 |
| 2 | 12 | **Permissions and staff scope done in cycle 3 (MAT-26).** Put `MATCHING.*` permissions on every endpoint. Add member, delegate and staff scope checks (`IStaffScopeReader`, `IMemberAccessReader`; matchmaker assignment). Secure or remove the anonymous `MatchCandidate` scaffold endpoints and MCP tools. Check ownership on override delete | MAT-26, MAT-27; MAT-033, MAT-034, MAT-035 |
| 3 | 7.1, 7.3 | Persist `MatchResult`, `DirectionalMatchResult` and `MatchCriterionResult` (canonical pair, unique index, statuses CURRENT, STALE, INVALIDATED, FAILED), keeping history instead of overwriting | MAT-01, MAT-02, MAT-20; MAT-024, MAT-025, MAT-027 |
| 4 | 11.5 | Move recommendations to the criterion evaluator: mutual eligibility, then mutual score, then coverage. Retire the dimension scorer and `IMatchScoreReader`'s use of it. Matchmaker picks must still pass eligibility, or be shown as Review Required | MAT-23; MAT-005, MAT-012 |
| 5 | 8.1 | Add `/evaluate`, `/evaluate/reverse`, `/evaluate/mutual`, `/results/{id}`, `/results/{id}/explanation` and `/validate`, with explanation privacy filtering (never return the other member's private preferences) and matching MCP tools | MAT-25, MAT-17; MAT-001, MAT-002, MAT-003, MAT-036 |
| 6 | 13.2, 9 | Gate sensitive fields (religion, caste, community) behind a platform approval, not only `IsSensitive`. Return recommendation cards through the Profile privacy projection | MAT-26; MAT-033 |
| 7 | 4.4 | Validate weights on the new engine: non-negative, bounded, and a total effective weight | MAT-13 |

### P1

| # | Spec | Gap | Story / acceptance |
|---|------|-----|--------------------|
| 8 | 7.1 (5-7), 10 | Add `MatchingAlgorithmVersion`, `MatchingCategoryConfiguration` and `MatchingFieldConfiguration`, with draft, validate, publish and retire. Published versions are immutable. Add the `/configuration/*` APIs and the tenant and branch allowed configuration | MAT-18, MAT-19; MAT-026 |
| 9 | 6.1, 11 | Event consumers (`IProfileEventSubscriber`, `IPreferenceEventSubscriber`, `IMemberEventSubscriber`, block and privacy events), impact-based recalculation, `MatchingRecalculationJob` with an idempotency key, retries and priorities | MAT-21, MAT-22; MAT-028, MAT-029, MAT-030, MAT-031, MAT-040 |
| 10 | 7.1 (9), 8.2 | Recommendation states New, Shown, Viewed, Dismissed, Expired and Invalidated. Recommendation id routes, view, restore, refresh and detail. A link to `MatchResultId` and the rank | MAT-24; MAT-038 |
| 11 | 7.1 (1), 6 | `MatchingRequest` lifecycle (type, trigger, status, error code) | MAT-03 |
| 12 | 3.1, 4.5 | Multi-select evaluator (known languages, hobbies). Snapshot fields for community, caste, sub-community, children, employment type, rashi, manglik and country (needs Profile to add them to `MatchProfileSnapshot`) | MAT-04, MAT-09 |
| 13 | 4.7 | Income evaluator with currency normalization through a new exchange-rate socket in `Integrations.Abstractions`, recording the rate and timestamp | MAT-07; MAT-016 |
| 14 | 9.1-9.4 | Member screens: My Matches, Match details (directional, reverse, mutual, eligibility, coverage, criterion groups), mutual unavailable or incomplete states, history, recommendation settings. Data Entry matchmaker evaluation of assigned members | MAT-28, MAT-29, MAT-27 |
| 15 | 15 | Tests for a disabled field (MAT-011), zero applicable weight (MAT-020), the section 15.1 edge cases and cross-brick integration | MAT-33 |
| 16 | 4.6 | Configurable inclusive or exclusive age bounds and a business timezone | MAT-07 |

### P2

| # | Spec | Gap | Story / acceptance |
|---|------|-----|--------------------|
| 17 | 8.4, 7.1 (11) | `MatchOverrideRequest` review workflow (request, approve, reject) in place of the immediate overrides | MAT-31; MAT-037 (principle already holds) |
| 18 | 13.3, 13.4 | Audit of privileged calculations and configuration changes, rate limits, batch size limits and enumeration protection | MAT-32 |
| 19 | 8.3, 9 | Algorithm administration screen (versions, field and category weights, preview). The current Metadata screen edits the old dimension weights only | MAT-30 |
| 20 | 4.8 | Region hierarchy, distance and relocation evaluation from approved geographic data | MAT-10; MAT-017 |
| 21 | 4.9, 4.10 | Horoscope rule set versioned in the algorithm (rashi, manglik, Dina koota). Configurable and versioned score bands | BL-13-02; MAT-018 |
| 22 | 14 | Performance: stop loading every profile per request, batch loading, cached algorithm versions, metrics for duration, queue depth and stale percentage, load tests | MAT-34 |
| 23 | 8.1 | `/evaluate/batch` and `/results/{id}/history` | MAT-25 |

## Next steps

1. P0 1, 2 and 6: safety and authorization on the endpoints that exist today, before anything new is exposed.
2. P0 3 to 5: store pair results, expose the evaluation and result endpoints, and move recommendations onto the criterion evaluator.
3. P1 8 and 9: versioned algorithm configuration and event-driven, idempotent recalculation.
