# Matching brick: gaps

This file compares the specification "06. Matching — Detailed Functional & Technical Requirements" with the code in `src/Bricks/06.Matching`. The stories are MAT-01 to MAT-34 in `jira/plan/backlog/10-matching.json` (epic EPIC-13).

Last reviewed: 2026-12-05.

## Two engines today

| Engine | Where | Used by |
|--------|-------|---------|
| Dimension scorer (before this spec) | `Domain/Rules` (`MustHaveFilter`, `CompatibilityScorer`, `DimensionChecks`) | Daily recommendations, `IMatchScoreReader` (Search) |
| Criterion evaluator (this spec, algorithm `1.0.0`) | `Domain/Evaluation` (`MatchPairEvaluator`, `DirectionalEvaluator`, `CriterionEvaluatorRegistry`) | Unit tests only; no endpoint, storage or recommendation uses it yet |

Recommendations move to the criterion evaluator in MAT-23. Until then, the dimension scorer still fails a Must Have when the value is unknown, unless the field's policy passes it. The spec does not allow that.

## Decisions taken (section 19 of the spec)

| Decision | What the code does |
|----------|--------------------|
| Weighted rule-based scoring | `ScoreCalculator`: S = Σ(weight × result) / Σ weight of evaluated Preferred criteria |
| Both directions calculated independently | `MatchPairEvaluator` runs `DirectionalEvaluator` once per member, each with that member's own published criteria |
| Mutual score = geometric mean | `ScoreCalculator.CombineMutually`; only when both directions are Completed and neither direction is Not Eligible |
| Must Have and Excluded are hard gates | `EligibilityRules`; eligibility is separate from the score |
| Acceptable gives no bonus | Weight 0; the outcome is still reported, and missing data under the Requires Review policy asks for a review |
| Unknown values are configurable | `MatchUnknownPolicy` comes from the Preferences field catalogue: Fail → Exclude, Review → Requires Review, Pass or Ignore → Neutral. An exclusion is never applied on missing data |
| Coverage is separate from the score | `DirectionalMatch.Coverage`. The status is Incomplete below the algorithm's minimum coverage (50% in 1.0.0) |
| Infrastructure | SQL Server (project decision), not PostgreSQL |

Deviation: `ICriterionEvaluator.Evaluate` is synchronous because evaluators are pure in-memory rules. Data loading stays async in the services.

## Built

- **Contract (MAT-05):** `MatchCriterion` (field, mode, operator, values, range, weight, unknown policy) on `MatchPreferenceSnapshot.Criteria`. It is filled from the published preference version by `PreferenceMatchRules.ListMatchCriteria`. `MatchProfileSnapshot.VersionNumber` carries the published profile version.
- **Evaluators (MAT-06 to MAT-10):**
  - `NumericRangeEvaluator`: age and height, with a per-field tolerance for partial matches.
  - `LookupEvaluator`: In, NotIn, Equals, NotEquals and the Excluded mode.
  - `EducationLevelEvaluator`: ranked levels; qualifications are mapped to levels.
  - `LocationEvaluator`: exact city gives a match; the same preferred state gives a partial match.
  - A partial result on a Must Have or Excluded criterion counts as a mismatch.
- **Outcomes (section 3.3):** all eight outcomes. Unknown, Not Disclosed and No Match stay distinct.
  - Informational, disabled and unsupported fields are Not Evaluated.
  - A non-numeric value or an education value that cannot be mapped is Invalid Data.
- **Results:** each direction records its score, coverage, eligibility with reason codes, status (Completed, Incomplete, Not Enough Data, No Preferences), the criterion results, a breakdown, the preference and profile versions, the algorithm version and the calculation time.
  - The mutual result has a score, an eligibility and a status (Completed, Incomplete, Not Available).
  - `MatchPairKey` gives one canonical key per pair.
  - `ScoreBands` holds the presentation labels.
- **Tests:** `DirectionalEvaluatorTests` and `MutualCompatibilityTests` cover MAT-004 to MAT-014, MAT-019 to MAT-025 and the section 4.1 and 5.3 worked examples.

## Gaps

| # | Spec section | Gap | Status | Story |
|---|--------------|-----|--------|-------|
| 1 | 7 | No persisted MatchResult, DirectionalMatchResult, MatchCriterionResult, MatchExplanation or MatchingRequest; results are not stored or kept as history | Missing | MAT-02, MAT-03, MAT-20 |
| 2 | 7.1 (5), 10 | Algorithm 1.0.0 is defined in code; there is no draft, publish or retire step, no tenant or branch configuration, no category weights | Partial | MAT-18, MAT-19 |
| 3 | 4.7 | Income is Not Evaluated: no approved currency normalization | Missing | MAT-07 |
| 4 | 4.5, 3.1 | Multi-select fields (languages, hobbies), community, caste and the other catalogue fields are not on the profile snapshot, so they are Not Evaluated | Missing | MAT-04, MAT-09 |
| 5 | 4.8 | No region, distance or relocation evaluation | Missing | MAT-10 |
| 6 | 4.9 | The horoscope criterion is a nakshatra lookup; Dina koota compatibility lives only in the old engine | Partial | BL-13-02 |
| 7 | 8 | No `/evaluate`, `/results`, `/explanation`, `/history` or algorithm configuration endpoints; no MCP tools for the new engine | Missing | MAT-25 |
| 8 | 11.5 | Recommendations still use the dimension scorer | Partial | MAT-23 |
| 9 | 7.1 (9) | Recommendation statuses are Active and Dismissed only; no viewed, restored or expired states | Partial | MAT-24 |
| 10 | 6.1, 11 | No event consumers, impact-based recalculation, idempotency keys or result staleness | Missing | MAT-21, MAT-22 |
| 11 | 12, 13 | No MATCHING.* permissions, block or discoverability checks, explanation privacy filtering, rate limits or audit | Missing | MAT-26, MAT-32, MAT-17 |
| 12 | 12.2 | Matchmaker overrides exist; assignment scope and the review workflow do not | Partial | MAT-27, MAT-31 |
| 13 | 9 | No member screens for directional or mutual results, coverage or explanations; no algorithm administration screen | Missing | MAT-28, MAT-29, MAT-30 |
| 14 | 14, 15 | No integration, edge-case or performance tests | Missing | MAT-33, MAT-34 |

## Next steps

1. MAT-02, MAT-20 and MAT-25: store pair results and expose `/api/matching/evaluate/mutual` and `/results/{id}`, with MAT-26 access checks.
2. MAT-23: rank recommendations by mutual eligibility, mutual score and coverage, and retire the dimension scorer.
3. MAT-18 and MAT-19: move algorithm 1.0.0 into a stored, versioned configuration.
