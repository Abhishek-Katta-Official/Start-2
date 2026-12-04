# 06 - Matching

**Group:** Discovery & Matching
**Main entity:** `MatchRecommendation`
**REST route:** `/api/matching`
**MCP tool prefix:** `matching_`

## Responsibility

Match Engine: two-way Must Have filters, weighted compatibility score, horoscope match and matchmaker overrides. Produces explained daily recommendations.

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md) and [Phase 3](../../../docs/requirements/phase-3-match-engine-recommendations.md).

## How a recommendation is made

1. **Pool:** every published profile (`IMatchProfileSource`, implemented by the Profile brick) with its partner preferences (`IMatchPreferenceSource`, implemented by the Preferences brick).
2. **Exclusions:** the member, candidates the member dismissed (never re-recommended) and candidates a matchmaker removed.
3. **Must Haves (`MustHaveFilter`):** opposite gender, the member's Must Have preferences hold for the candidate, and the candidate's Must Haves hold for the member. An unknown value fails a Must Have.
4. **Score (`CompatibilityScorer`):** the sum of the weights of the matched dimensions (`DimensionChecks`). Max score is the sum of the weights that applied.

   | Dimension | Matches when |
   |-----------|--------------|
   | Age | Within the preferred age range; with no range, within 5 years |
   | Location | In a preferred city; with no cities, the same state |
   | Education | A preferred education; with none, the same education |
   | Career | The candidate lists an occupation |
   | Income | Both disclose income in the same or adjacent band |
   | Lifestyle | Same diet and no different smoking or drinking habit |
   | Family | Same family values, or the same family type when values are missing |
   | Preferences | Height, religion, mother tongue and marital status preferences all hold |
   | Horoscope | Only when both opted in with a birth star and horoscope matching is enabled: the Dina koota count from the bride's star to the groom's star leaves 0, 2, 4, 6 or 8 after dividing by 9 |

5. **Top N:** matchmaker picks first (they skip the Must Have filters), then the engine's best scores up to the daily limit.

Weights, the horoscope switch and the daily limit live in `MatchScoringSettings` and are edited in the Metadata Portal. Recommendations are rebuilt nightly at 02:00 UTC (`DailyRecalculationSchedule` through `IBackgroundJobScheduler`), on read when the member's profile, preferences or the weights changed since today's run, and after every override.

## Criterion evaluator (algorithm 1.0.0)

`Domain/Evaluation` implements the detailed specification (see [docs/gaps/matching-brick.md](../../../docs/gaps/matching-brick.md)). `MatchPairEvaluator` evaluates both directions with each member's published criteria (`MatchPreferenceSnapshot.Criteria`), then combines them:

- **Per criterion:** `CriterionEvaluatorRegistry` picks the approved evaluator for the field (`MatchingAlgorithmCatalogue.Initial`) and returns one of eight outcomes with a reason code. Unknown and undisclosed values follow the criterion's `MatchUnknownPolicy`.
- **Per direction:** the weighted score of Preferred criteria, coverage, eligibility from Must Have and Excluded criteria (separate from the score), status, and the preference, profile and algorithm versions.
- **Mutual:** the geometric mean of both scores, only when both directions are Completed and both are eligible.

Recommendations still use the dimension scorer below until MAT-23.

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Matching.Domain` | `Entities/` (`MatchRecommendation`, `MatchOverride`, `MatchScoringSettings`, scaffold `MatchCandidate`), `Enums/`, `Events/`, `Rules/` (filters, scorer, horoscope), `Scoring/` (weights, evaluation, party), `Repositories/` | SharedKernel |
| `Matrimony.Matching.Models` | `ValueObjects/` used by business logic | none |
| `Matrimony.Matching.DTOs` | `Requests/`, `Responses/` | none |
| `Matrimony.Matching.BusinessLogicServices` | `Interfaces/`, `Services/`, `Helpers/` (`MatchPool`, `RecommendationBuilder`, `DailyRecommendationRefresher`), `Mappers/` | Domain, Models, DTOs, Integrations.Abstractions |
| `Matrimony.Matching.Infrastructure` | `Persistence/MatchingDbContext` (schema `matching`), `Configurations/`, `Migrations/`, `Repositories/` | Domain, DataLayer |
| `Matrimony.Matching.Api` | `Endpoints/`, `MatchingApiRegistration` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Matching.Mcp` | `Tools/`, `MatchingMcpRegistration` | BusinessLogicServices, DTOs, Infrastructure |

Unit tests: `tests/Matrimony.Matching.Tests`.

## REST endpoints

| Method | Route | Policy | Service method |
|--------|-------|--------|----------------|
| GET | `/api/matching/recommendations` | SignedIn | `IMatchRecommendationService.ListTodayAsync` |
| POST | `/api/matching/recommendations/{candidateUserId}/dismiss` | SignedIn | `IMatchRecommendationService.DismissAsync` |
| GET | `/api/matching/members/{memberUserId}/recommendations` | Staff | `IMatchRecommendationService.ListTodayAsync` |
| GET | `/api/matching/overrides?memberUserId=` | Staff | `IMatchOverrideService.ListForMemberAsync` |
| POST | `/api/matching/overrides` | Staff | `IMatchOverrideService.AddAsync` |
| DELETE | `/api/matching/overrides/{id}` | Staff | `IMatchOverrideService.RemoveAsync` |
| GET | `/api/matching/weights` | Staff | `IMatchScoringSettingsService.ReadAsync` |
| PUT | `/api/matching/weights` | PlatformAdmin | `IMatchScoringSettingsService.UpdateAsync` |
| POST | `/api/matching/recalculate` | PlatformAdmin | `IMatchRecalculationService.RecalculateAllAsync` |
| GET, POST | `/api/matching`, `/api/matching/{id}`, `/api/matching/statistics` | none | scaffold `IMatchCandidateService` |

## MCP tools

| Tool | Read-only | Service method |
|------|-----------|----------------|
| `matching_list_recommendations` | Yes | `ListTodayAsync` |
| `matching_recalculate` | No | `RecalculateAllAsync` |
| `matching_read_weights` | Yes | `ReadAsync` |
| `matching_list`, `matching_find`, `matching_create`, `matching_calculate_statistics` | mixed | scaffold `IMatchCandidateService` |
