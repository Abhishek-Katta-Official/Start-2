# 06. Matching

Source: the detailed requirements document supplied by the product owner on 05 December 2026. Where it differs from CLAUDE.md (.NET 8, PostgreSQL, `/api/v1`, React web), CLAUDE.md wins; see [00-platform-baseline.md](00-platform-baseline.md) for the project adaptations.

# **06. Matching — Detailed Functional & Technical Requirements**

The **Matching brick** is responsible for calculating how well two matrimonial members align based on their profiles and partner preferences.

It answers:

- How compatible are these two members?
- How many of one member's preferences does the other member satisfy?
- How well do both members match each other's expectations?
- Which preferences match, partially match or do not match?
- Why has a particular compatibility score been assigned?
- Which candidates should be prioritized for recommendations?

For your .NET 8 Clean Architecture + React TypeScript platform, Matching should be an independent, versioned scoring and recommendation module.

**Matching brick — core responsibility**

# **78%**

Illustrative compatibility score, not an actual calculation

**Candidate A ↔ Candidate B**

- Age preference: Matched
- Education preference: Matched
- Location preference: Partially matched
- Lifestyle preference: Matched
- Height preference: Not matched

Matching must explain how the score was calculated, not just display a percentage.

## **1. Scope and ownership**

Matching is not another Search engine. Search discovers eligible candidates; Matching evaluates compatibility and ranks them.

| Brick            | Responsibility                                             |
| ---------------- | ---------------------------------------------------------- |
| Profile          | Owns the member's biodata.                                 |
| Preferences      | Owns partner expectations and their versions.              |
| Search           | Discovers and filters eligible candidates.                 |
| Matching         | Calculates compatibility and generates recommendations.    |
| Interest         | Handles expressing and responding to interest.             |
| Shortlist        | Stores saved candidates.                                   |
| Privacy & Safety | Controls access, discoverability, blocks and restrictions. |
| Subscription     | Controls matching and recommendation entitlements.         |
| Notification     | Delivers match and recommendation notifications.           |
| Member           | Owns member identity and membership lifecycle.             |

### **1.1 Example**

Suppose:

**Member A's preferences**

| Criterion | Requirement           | Mode      |
| --------- | --------------------- | --------- |
| Age       | 25–30                 | Must Have |
| Height    | 155–170 cm            | Preferred |
| Education | Master's or Doctorate | Preferred |
| Location  | Hyderabad             | Preferred |
| Diet      | Vegetarian            | Preferred |

**Member B's profile**

| Profile field | Value      |
| ------------- | ---------- |
| Age           | 27         |
| Height        | 165 cm     |
| Education     | Master's   |
| Location      | Bengaluru  |
| Diet          | Vegetarian |

Matching evaluates Member B against Member A's preferences and produces a directional compatibility result.

Now evaluate the opposite direction: Member A against Member B's preferences.

These two scores may be different.

**Important distinction:**

- A → B: How well does B match A's expectations?
- B → A: How well does A match B's expectations?
- Mutual compatibility: How well do both members match each other?

The Matching brick must support all three concepts.

## **2. Matching capabilities**

### **2.1 Matching modes**

| Mode                      | Description                                                                  |
| ------------------------- | ---------------------------------------------------------------------------- |
| One-Way Matching          | Evaluates Candidate B against Member A's preferences.                        |
| Reverse Matching          | Evaluates Member A against Candidate B's preferences.                        |
| Mutual Matching           | Combines both directional evaluations.                                       |
| Preference-Based Matching | Evaluates candidates using a member's active preferences.                    |
| Compatibility Ranking     | Ranks candidates by compatibility.                                           |
| Recommended Matches       | Produces candidates recommended for a member.                                |
| Batch Matching            | Calculates scores for a collection of candidates.                            |
| Matchmaker Matching       | Allows authorized matchmakers to evaluate assigned members.                  |
| Re-Matching               | Recalculates scores after relevant profile, preference or algorithm changes. |

### **2.2 Matching output**

For each evaluated member pair, Matching should produce:

1. Directional compatibility score.
2. Reverse compatibility score, if available.
3. Mutual compatibility score, if calculated.
4. Matched criteria.
5. Partially matched criteria.
6. Unmatched criteria.
7. Unknown or undisclosed criteria.
8. Must-have eligibility status.
9. Score breakdown by category.
10. Algorithm version.
11. Profile and preference versions used.
12. Calculation timestamp.

Matching should provide enough information to explain the result to authorized users without exposing private information.

## **3. Matching criteria and evaluation rules**

Matching consumes the criteria defined by Preferences and the candidate attributes published by Profile.

It must not independently invent a new set of partner preferences.

### **3.1 Supported criteria categories**

| Category             | Example fields                                   | Evaluation                                  |
| -------------------- | ------------------------------------------------ | ------------------------------------------- |
| Basic                | Age, height, marital status, children status     | Range, equality, lookup matching            |
| Religion / Community | Religion, community, sub-community, caste        | Lookup and configured relationship matching |
| Education            | Qualification, education level, specialization   | Hierarchical or equivalency matching        |
| Career               | Employment type, occupation, industry, job level | Exact or mapped category matching           |
| Income               | Annual income, currency                          | Numeric range after approved normalization  |
| Location             | Country, state, city, distance                   | Geographic and hierarchical matching        |
| Lifestyle            | Diet, smoking, drinking, fitness                 | Lookup, equality or multi-select matching   |
| Family               | Family type, family status, family values        | Structured lookup matching                  |
| Language             | Mother tongue, known languages                   | Exact or multi-select matching              |
| Horoscope            | Rashi, Nakshatra, Manglik status                 | Configured rule-based evaluation            |
| Custom criteria      | Tenant-approved custom fields                    | Approved evaluator only                     |

Each criterion must have a known data type, comparison rule and missing-data policy.

Do not evaluate arbitrary free-text descriptions as if they were structured criteria. For example, family descriptions and personal biographies should not automatically influence a compatibility percentage.

### **3.2 Preference modes and Matching behaviour**

Matching must understand the six concepts defined in Preferences.

| Preference mode | Matching behaviour                                                                                     |
| --------------- | ------------------------------------------------------------------------------------------------------ |
| MUST_HAVE       | Eligibility gate. A confirmed mismatch makes the candidate ineligible for that preference set.         |
| PREFERRED       | Contributes to compatibility score.                                                                    |
| ACCEPTABLE      | Checks whether the candidate falls within an acceptable range; normally no bonus by itself.            |
| EXCLUDED        | Explicit exclusion rule. A confirmed match with the excluded condition makes the candidate ineligible. |
| INFORMATIONAL   | Display-only information; does not affect score or eligibility.                                        |
| No preference   | No evaluation or penalty.                                                                              |

**Important:** A `MUST_HAVE` failure must not be hidden by a high percentage score.

For example, a candidate may receive 92% on preferred criteria but fail a must-have age range. The result must be:

```
Compatibility score: 92%
Eligibility: NOT_ELIGIBLE
Reason: Must-have age requirement not satisfied
```

The percentage and eligibility are separate outputs.

Search should normally apply hard eligibility filters before sending candidates to Matching. Matching must still independently evaluate the hard criteria and report the result so that its output is auditable and safe.

### **3.3 Match outcomes**

For each criterion, support these outcomes:

| Outcome        | Meaning                                                          |
| -------------- | ---------------------------------------------------------------- |
| MATCH          | Candidate satisfies the criterion.                               |
| PARTIAL_MATCH  | Candidate partially satisfies a permitted range or mapped value. |
| NO_MATCH       | Candidate does not satisfy the criterion.                        |
| UNKNOWN        | Candidate data is unavailable.                                   |
| NOT_DISCLOSED  | Candidate intentionally withheld the information.                |
| NOT_APPLICABLE | Criterion does not apply to this candidate.                      |
| NOT_EVALUATED  | Criterion is disabled or not included in the evaluation.         |
| INVALID_DATA   | Source data is inconsistent or invalid.                          |

Do not collapse `UNKNOWN`, `NOT_DISCLOSED` and `NO_MATCH` into one result.

### **3.4 Missing-data policy**

Matching must support a configurable policy for missing candidate values.

| Policy                  | Behaviour                                                 |
| ----------------------- | --------------------------------------------------------- |
| UNKNOWN_NEUTRAL         | Does not count as a match or mismatch; report separately. |
| UNKNOWN_AS_MISMATCH     | Treat missing data as not satisfying the criterion.       |
| UNKNOWN_REQUIRES_REVIEW | Flag the result for human review.                         |
| UNKNOWN_EXCLUDE         | Candidate is not eligible for the relevant evaluation.    |

Recommended initial defaults:

- Must-have: `UNKNOWN_REQUIRES_REVIEW` or a stricter configured eligibility rule.
- Preferred: `UNKNOWN_NEUTRAL`.
- Acceptable: `UNKNOWN_REQUIRES_REVIEW` where the value is important.
- Informational: `UNKNOWN_NEUTRAL`.
- Excluded: only exclude when there is reliable evidence that the exclusion condition applies.

These policies must be configurable within platform guardrails. A missing value must never be silently treated as a confirmed mismatch.

## **4. Compatibility scoring engine**

This is the central component of the Matching brick.

The scoring engine must be configurable, deterministic, versioned and explainable.

### **4.1 Score calculation**

For the initial version, use a weighted scoring model.

Each preferred criterion has:

- Weight.
- Evaluation result.
- Score contribution.
- Category.
- Priority.
- Missing-data policy.

Example:

| Criterion | Weight  | Evaluation    | Score contribution |
| --------- | ------- | ------------- | ------------------ |
| Height    | 15      | MATCH         | 15                 |
| Education | 25      | MATCH         | 25                 |
| Location  | 20      | PARTIAL_MATCH | 10                 |
| Diet      | 15      | MATCH         | 15                 |
| Career    | 25      | NO_MATCH      | 0                  |
| **Total** | **100** |               | **65**             |

For this example:

\\[ \text{Compatibility Score} = \frac{\text{Earned Weight}}{\text{Applicable Weight}} \times 100 \\]

\\[ =\frac{65}{100}\times100=65\\% \\]

The partial location match earns 50% of its criterion weight.

### **4.2 General scoring formula**

Let:

- \\(W_i\\) = weight assigned to criterion \\(i\\).
- \\(R_i\\) = normalized evaluation result between 0 and 1.
- \\(E\\) = criteria included in the score calculation.

Then:

\\[ S = \frac{\sum\_{i \in E} W_i R_i} {\sum\_{i \in E} W_i} \times 100 \\]

Where:

- Exact match: \\(R_i=1\\)
- Partial match: \\(0\<R_i<1\\)
- No match: \\(R_i=0\\)

Unknown and undisclosed values must follow the configured policy. If the neutral policy excludes unknown criteria from the denominator, Matching must also report coverage so a score based on very little information is not presented as equally reliable.

### **4.3 Score coverage**

A score alone is insufficient.

Consider two results:

- Candidate A: 90% score with 100% criteria coverage.
- Candidate B: 90% score with 40% criteria coverage.

They should not appear equally reliable.

Calculate:

\\[ \text{Coverage} = \frac{\text{Evaluated Preferred Weight}} {\text{Total Preferred Weight}} \times 100 \\]

Example:

**Candidate A**

# **90%**

High coverage

Compatibility score

Coverage

**100%**

**Candidate B**

# **90%**

Low coverage

Compatibility score

Coverage

**40%**

Illustrative example. The UI should show both metrics and avoid overstating confidence.

Do not use coverage as a hidden score penalty unless the algorithm explicitly defines and versions that rule.

### **4.4 Weight management**

Recommended initial configuration:

| Category          | Example weight |
| ----------------- | -------------- |
| Basic             | 20             |
| Education         | 20             |
| Career and income | 15             |
| Location          | 15             |
| Lifestyle         | 15             |
| Family            | 10             |
| Horoscope         | 5              |
| **Total**         | **100**        |

These values are only example defaults. They must not be universally forced on every member.

Requirements:

- Each criterion weight must be configurable.
- Disabled criteria must not contribute.
- Weights must be non-negative.
- Preferred criteria must have a defined weighting strategy.
- The total effective weight must be validated.
- A zero applicable-weight case must return `NOT_ENOUGH_DATA`, not divide by zero.
- Member-entered preferences should not be silently overridden by tenant scoring settings.
- Platform policies must control which sensitive fields may contribute to scoring.

### **4.5 Different criterion evaluation strategies**

Not every criterion should use simple equality.

| Criterion  | Example evaluation                              |
| ---------- | ----------------------------------------------- |
| Age        | Exact range or configured age-distance function |
| Height     | Exact range or graduated range matching         |
| Education  | Education hierarchy and equivalency mapping     |
| Income     | Numeric range and currency normalization        |
| Location   | Exact city, same region, or geographic distance |
| Languages  | Intersection of supported language codes        |
| Diet       | Exact lookup or approved compatibility mapping  |
| Occupation | Standardized occupation taxonomy                |
| Horoscope  | Explicit configured rule set                    |

Each evaluation strategy must be implemented through a controlled evaluator registry.

Example:

```
public interface ICriterionEvaluator
{
    string FieldCode { get; }

    Task<CriterionEvaluationResult> EvaluateAsync(
        CriterionEvaluationContext context,
        CancellationToken cancellationToken);
}
```

Implement separate evaluators for numeric ranges, lookup values, multi-select values, geographic conditions and hierarchical lookups.

Do not allow a tenant to upload executable scoring scripts or arbitrary SQL.

### **4.6 Age evaluation**

For age:

- Calculate age from the source DateOfBirth.
- Use a consistent business timezone.
- Do not use stale age values stored permanently in the index.
- Support inclusive and exclusive range boundaries as configured.
- Handle leap-year birthdays correctly.
- Do not expose exact DOB in explanations.

### **4.7 Income evaluation**

For income:

- Normalize currencies only using an approved exchange-rate source.
- Record conversion rate, currency and conversion timestamp.
- Do not compare different currencies without normalization.
- Handle undisclosed income separately.
- Avoid displaying actual income in score explanations unless the requester is authorized.

### **4.8 Location evaluation**

For location:

- Exact city can receive a full match.
- Same state or region can receive a partial match if the configured evaluator allows it.
- Distance matching may use approximate location data.
- Relocation willingness can influence evaluation only when explicitly configured.
- Never reveal exact private coordinates or addresses.

### **4.9 Horoscope evaluation**

Horoscope compatibility should be an optional evaluator.

Requirements:

- Enabled only where platform policy and member preferences permit.
- No assumption that all members want horoscope matching.
- Missing horoscope data must not automatically be a mismatch.
- Rules must be explicitly documented and versioned.
- Show the result as a separate category.
- Do not claim scientific certainty or guarantee relationship success.

### **4.10 Score interpretation**

You may define presentation bands, for example:

| Score  | Display label |
| ------ | ------------- |
| 90–100 | Very High     |
| 75–89  | High          |
| 60–74  | Moderate      |
| 40–59  | Low           |
| 0–39   | Very Low      |

These labels are presentation conventions, not evidence of relationship success. They must be configurable and versioned independently of the scoring algorithm.

## **5. One-way, reverse and mutual compatibility**

This is a particularly important requirement for a matrimonial platform.

### **5.1 Directional compatibility**

Suppose Member A wants:

- Age 25–30.
- Master's degree.
- Hyderabad.
- Vegetarian.

Member B satisfies three of these four criteria.

A → B measures how well B matches A's preferences.

It does not automatically tell us whether A matches B's preferences.

### **5.2 Reverse compatibility**

Now assume Member B wants:

- Age 24–29.
- Bachelor's degree or above.
- Bengaluru or Hyderabad.
- Vegetarian.

Member A might satisfy all four.

B → A measures the reverse compatibility.

### **5.3 Mutual compatibility**

Mutual compatibility combines both directional scores.

For an initial model, I recommend the geometric mean:

\\[ M = \sqrt{S\_{AB} \times S\_{BA}} \\]

Where:

- \\(S\_{AB}\\) = how well B matches A.
- \\(S\_{BA}\\) = how well A matches B.
- \\(M\\) = mutual compatibility.

Example:

| Measurement | Score  |
| ----------- | ------ |
| A → B       | 90%    |
| B → A       | 60%    |
| Mutual      | 73.48% |

\\[ M=\sqrt{90\times60}=73.48 \\]

The geometric mean is useful because a very high one-way score cannot completely hide a low reverse score.

**Rules:**

- Calculate directional scores independently.
- Never assume both members have identical preferences.
- If either member has no active preferences, return the available directional score but set mutual compatibility to `NOT_AVAILABLE`.
- If either direction has insufficient data, mutual compatibility must be marked `INCOMPLETE` unless a specifically approved policy defines another treatment.
- Store both directional results and the mutual result.
- Do not combine eligibility and compatibility into one number.

### **5.4 Mutual eligibility**

The result should include both directional eligibility states.

Example:

```
A → B: ELIGIBLE
B → A: NOT_ELIGIBLE

Mutual eligibility: NOT_ELIGIBLE
Mutual score: NOT_AVAILABLE
```

A candidate should not be labelled a mutual match when one member fails a confirmed must-have requirement of the other.

The platform may still allow authorized users to inspect directional compatibility, subject to privacy and product policy.

## **6. Matching workflow**

1. **Receive matching request**

   Identify requester, candidate IDs, matching mode and execution context.
2. **Authorize request**

   Check member ownership, delegated authority, matchmaker assignment, tenant scope and subscription entitlements.
3. **Resolve source versions**

   Retrieve the appropriate ProfileVersion and active published PreferenceVersion for each direction.
4. **Check eligibility**

   Confirm that both members are eligible for the requested evaluation. Respect member lifecycle, discoverability, blocks and restrictions.
5. **Build evaluation context**

   Load criteria, values, field definitions, approved mappings, weights and missing-data policies.
6. **Evaluate each criterion**

   Run the correct evaluator for each criterion and produce a structured outcome.
7. **Calculate directional scores**

   Calculate A → B and B → A independently.
8. **Calculate mutual result**

   Calculate mutual score only when both directional results are sufficiently complete and eligible.
9. **Generate explanations**

   Produce matched, partial, unmatched and unknown criterion summaries.
10. **Persist result and publish events**

    Save the calculation with source and algorithm versions. Notify downstream consumers when necessary.

### **6.1 Matching triggers**

Matching should support the following triggers:

| Trigger                        | Expected action                                           |
| ------------------------------ | --------------------------------------------------------- |
| Profile published              | Candidate becomes available for matching                  |
| Profile updated                | Recalculate affected pairs                                |
| Preference version published   | Recalculate affected pairs                                |
| Preference set activated       | Start matching with the new version                       |
| Preference set paused          | Stop generating new recommendations from it               |
| Member suspended               | Invalidate eligibility                                    |
| Member closed                  | Invalidate eligibility                                    |
| Privacy changed                | Re-evaluate eligibility and visibility                    |
| Scoring configuration changed  | Recalculate using the new algorithm/configuration version |
| New candidate indexed          | Evaluate against relevant members                         |
| Matchmaker requests evaluation | Calculate requested pair                                  |
| Scheduled recommendation job   | Generate recommendations in batches                       |

Do not recalculate every member pair after every change. Use an impact-based recalculation strategy.

For example, when a member changes their height, identify the affected candidate pairs and recalculate only those pairs.

## **7. Matching data model**

Matching owns calculation records, scoring configurations, evaluator definitions, match results and recommendation decisions. It does not own the original profile or preference values.

### **7.1 Core entities**

**1.&#x20;**`MatchingRequest`

Represents a matching calculation request.

| Property           | Type      | Purpose                                            |
| ------------------ | --------- | -------------------------------------------------- |
| Id                 | UUID      | Request identifier                                 |
| RequestType        | Enum      | ONE_WAY, REVERSE, MUTUAL, BATCH, RECOMMENDATION    |
| RequesterMemberId  | UUID      | Member requesting evaluation                       |
| CandidateMemberId  | UUID?     | Candidate being evaluated                          |
| TenantId           | UUID?     | Tenant context                                     |
| BranchId           | UUID?     | Branch context                                     |
| RequestedByUserId  | UUID      | Actor                                              |
| TriggerSource      | Enum      | MANUAL, PROFILE_EVENT, PREFERENCE_EVENT, SCHEDULED |
| Status             | Enum      | PENDING, RUNNING, COMPLETED, FAILED, CANCELLED     |
| AlgorithmVersionId | UUID      | Scoring version                                    |
| StartedAt          | DateTime? | Execution start                                    |
| CompletedAt        | DateTime? | Execution completion                               |
| ErrorCode          | String?   | Stable error code                                  |
| CreatedAt          | DateTime  | Creation timestamp                                 |

**2.&#x20;**`MatchResult`

Represents the overall evaluation between two members.

| Property             | Type      | Purpose                              |
| -------------------- | --------- | ------------------------------------ |
| Id                   | UUID      | Result identifier                    |
| MemberAId            | UUID      | First member                         |
| MemberBId            | UUID      | Second member                        |
| DirectionalScoreAB   | Decimal?  | B against A's preferences            |
| DirectionalScoreBA   | Decimal?  | A against B's preferences            |
| MutualScore          | Decimal?  | Mutual compatibility                 |
| EligibilityAB        | Enum      | A → B eligibility                    |
| EligibilityBA        | Enum      | B → A eligibility                    |
| MutualEligibility    | Enum      | Overall eligibility                  |
| CoverageAB           | Decimal?  | Coverage in first direction          |
| CoverageBA           | Decimal?  | Coverage in reverse direction        |
| ConfidenceLevel      | Enum      | Configured data-confidence indicator |
| AlgorithmVersionId   | UUID      | Algorithm used                       |
| ProfileVersionAId    | UUID      | Profile source version               |
| ProfileVersionBId    | UUID      | Profile source version               |
| PreferenceVersionAId | UUID?     | Preference source version            |
| PreferenceVersionBId | UUID?     | Preference source version            |
| CalculatedAt         | DateTime  | Calculation time                     |
| ValidUntil           | DateTime? | Optional validity limit              |
| Status               | Enum      | CURRENT, STALE, INVALIDATED, FAILED  |

Use a deterministic canonical pair identity, such as the ordered pair of Member IDs, to avoid creating duplicate pair records for A/B and B/A.

**3.&#x20;**`DirectionalMatchResult`

Stores each direction independently.

| Property            | Type     | Purpose                                          |
| ------------------- | -------- | ------------------------------------------------ |
| Id                  | UUID     | Identifier                                       |
| MatchResultId       | UUID     | Parent result                                    |
| SourceMemberId      | UUID     | Preference owner                                 |
| CandidateMemberId   | UUID     | Profile being evaluated                          |
| PreferenceVersionId | UUID     | Preference version                               |
| ProfileVersionId    | UUID     | Candidate profile version                        |
| Score               | Decimal? | Directional score                                |
| Coverage            | Decimal  | Evaluated criteria coverage                      |
| Eligibility         | Enum     | ELIGIBLE, NOT_ELIGIBLE, REVIEW_REQUIRED, UNKNOWN |
| EvaluationStatus    | Enum     | COMPLETED, INCOMPLETE, FAILED                    |
| CalculatedAt        | DateTime | Calculation time                                 |

**4.&#x20;**`MatchCriterionResult`

Stores the result of evaluating one criterion.

| Property                 | Type     | Purpose                                       |
| ------------------------ | -------- | --------------------------------------------- |
| Id                       | UUID     | Identifier                                    |
| DirectionalMatchResultId | UUID     | Directional result                            |
| FieldCode                | String   | Criterion code                                |
| CategoryCode             | String   | Category                                      |
| MatchMode                | Enum     | Preference mode                               |
| Operator                 | Enum     | Evaluation operator                           |
| Outcome                  | Enum     | MATCH, PARTIAL_MATCH, NO_MATCH, UNKNOWN, etc. |
| Weight                   | Decimal  | Criterion weight                              |
| NormalizedScore          | Decimal? | Score from 0 to 1                             |
| ScoreContribution        | Decimal? | Earned contribution                           |
| ReasonCode               | String   | Explainable reason                            |
| EvaluatorVersion         | String   | Evaluator version                             |
| CreatedAt                | DateTime | Creation time                                 |

Avoid storing unnecessary copies of sensitive candidate values. Where evidence snapshots are required, use encrypted, access-controlled storage and appropriate retention.

**5.&#x20;**`MatchingAlgorithmVersion`

Stores a version of the scoring algorithm.

| Property              | Type      | Purpose                        |
| --------------------- | --------- | ------------------------------ |
| Id                    | UUID      | Identifier                     |
| VersionNumber         | String    | Version                        |
| Name                  | String    | Algorithm name                 |
| Description           | String    | Explanation                    |
| ScoringMethod         | Enum      | WEIGHTED, RULE_BASED, HYBRID   |
| ConfigurationSnapshot | JSONB     | Complete scoring configuration |
| Status                | Enum      | DRAFT, PUBLISHED, RETIRED      |
| EffectiveFrom         | DateTime  | Start time                     |
| PublishedAt           | DateTime? | Publish time                   |
| PublishedBy           | UUID?     | Administrator                  |

Published algorithm versions must be immutable. A change to weights, mappings, scoring rules or missing-data policies must create a new version.

**6.&#x20;**`MatchingCategoryConfiguration`

Defines category-level scoring.

- Id
- AlgorithmVersionId
- CategoryCode
- CategoryWeight
- IsEnabled
- MinimumApplicableWeight
- DisplayOrder

**7.&#x20;**`MatchingFieldConfiguration`

Defines criterion-level scoring.

- Id
- AlgorithmVersionId
- FieldCode
- EvaluatorType
- DefaultWeight
- MinimumWeight
- MaximumWeight
- PartialMatchStrategy
- UnknownDataPolicy
- IsEnabled
- IsSensitive
- DisplayOrder

**8.&#x20;**`MatchExplanation`

Stores a structured explanation of a directional result.

- Id
- DirectionalMatchResultId
- SummaryCode
- SummaryText
- MatchedCount
- PartialCount
- UnmatchedCount
- UnknownCount
- ExplanationData
- CreatedAt

Use structured reason codes as the source of truth. Text can be generated for different interfaces or languages.

**9.&#x20;**`MatchRecommendation`

Represents a candidate recommended to a member.

- Id
- MemberId
- CandidateMemberId
- MatchResultId
- RecommendationSource
- RecommendationRank
- RecommendationStatus
- GeneratedAt
- ExpiresAt
- ViewedAt
- DismissedAt

Recommendation statuses may include:

`NEW`, `SHOWN`, `VIEWED`, `DISMISSED`, `EXPIRED`, `INVALIDATED`.

**10.&#x20;**`MatchingRecalculationJob`

Controls background recalculation.

- Id
- TriggerEventId
- MemberId
- CandidateMemberId
- RecalculationReason
- AlgorithmVersionId
- Status
- AttemptCount
- NextRetryAt
- CompletedAt
- ErrorCode

**11.&#x20;**`MatchOverrideRequest`

A separate workflow for authorized human review.

- Id
- MatchResultId
- RequestedByUserId
- ReasonCode
- Description
- RequestedAction
- Status
- ReviewedByUserId
- ReviewedAt
- DecisionReason

A human override must never rewrite the original calculated score. Store the calculated result and the human decision separately.

### **7.2 Entity relationship diagram**


### **7.3 Important data model decisions**

- One member pair should have a canonical identity.
- Each direction must have its own preference and profile version references.
- A new calculation should not overwrite the historical calculation.
- Store the algorithm version used for every result.
- Keep recommendation status separate from calculated compatibility.
- Keep human decisions separate from algorithmic outcomes.
- Use a unique idempotency key for recalculation jobs.
- Store only the necessary information to reproduce and explain a result.

## **8. Matching APIs**

Base route:

```
/api/v1/matching
```

Use DTOs and application contracts. Do not expose domain entities or EF Core entities directly.

### **8.1 Matching execution APIs**

| Method | Endpoint                                  | Purpose                                         |
| ------ | ----------------------------------------- | ----------------------------------------------- |
| POST   | `/evaluate`                               | Evaluate one member against another             |
| POST   | `/evaluate/reverse`                       | Evaluate reverse direction                      |
| POST   | `/evaluate/mutual`                        | Evaluate both directions                        |
| POST   | `/evaluate/batch`                         | Evaluate multiple candidates                    |
| GET    | `/members/{memberId}/matches`             | Get member's match results                      |
| GET    | `/members/{memberId}/matches/recommended` | Get recommended matches                         |
| GET    | `/results/{matchResultId}`                | Get match result                                |
| GET    | `/results/{matchResultId}/explanation`    | Get detailed explanation                        |
| GET    | `/results/{matchResultId}/history`        | Get calculation history                         |
| POST   | `/results/{matchResultId}/recalculate`    | Request recalculation                           |
| POST   | `/validate`                               | Validate whether an evaluation can be performed |

### **8.2 Recommendation APIs**

| Method | Endpoint                        | Purpose                                   |
| ------ | ------------------------------- | ----------------------------------------- |
| GET    | `/recommendations`              | Get recommendations for current member    |
| GET    | `/recommendations/{id}`         | Get recommendation detail                 |
| POST   | `/recommendations/{id}/view`    | Record recommendation viewed              |
| POST   | `/recommendations/{id}/dismiss` | Dismiss recommendation                    |
| POST   | `/recommendations/{id}/restore` | Restore eligible dismissed recommendation |
| POST   | `/recommendations/refresh`      | Request recommendation refresh            |

### **8.3 Algorithm configuration APIs**

| Method | Endpoint                                  | Purpose                             |
| ------ | ----------------------------------------- | ----------------------------------- |
| GET    | `/configuration/algorithms`               | List algorithm versions             |
| POST   | `/configuration/algorithms`               | Create draft algorithm              |
| GET    | `/configuration/algorithms/{id}`          | Get algorithm configuration         |
| PUT    | `/configuration/algorithms/{id}`          | Update draft configuration          |
| POST   | `/configuration/algorithms/{id}/validate` | Validate algorithm                  |
| POST   | `/configuration/algorithms/{id}/publish`  | Publish algorithm version           |
| POST   | `/configuration/algorithms/{id}/retire`   | Retire version                      |
| GET    | `/configuration/effective`                | Get effective scoring configuration |
| GET    | `/configuration/preview`                  | Preview a scoring result            |

Published algorithms must not be editable. Publishing a change creates a new version.

### **8.4 Human review APIs**

| Method | Endpoint                  | Purpose                         |
| ------ | ------------------------- | ------------------------------- |
| POST   | `/overrides`              | Request a human review          |
| GET    | `/overrides`              | List authorized review requests |
| GET    | `/overrides/{id}`         | Get review details              |
| POST   | `/overrides/{id}/approve` | Approve permitted action        |
| POST   | `/overrides/{id}/reject`  | Reject request                  |

The override workflow must not allow a user to falsify compatibility scores or bypass member consent and privacy restrictions.

### **8.5 Example: mutual evaluation request**

```
{
  "memberAId": "member-a-id",
  "memberBId": "member-b-id",
  "matchingMode": "MUTUAL",
  "algorithmVersion": "CURRENT_PUBLISHED",
  "includeExplanation": true
}
```

**Example response**

```
{
  "matchResultId": "match-result-id",
  "status": "COMPLETED",
  "matchingMode": "MUTUAL",
  "memberA": {
    "memberId": "member-a-id",
    "directionalScore": 90.0,
    "coverage": 100.0,
    "eligibility": "ELIGIBLE"
  },
  "memberB": {
    "memberId": "member-b-id",
    "directionalScore": 60.0,
    "coverage": 90.0,
    "eligibility": "ELIGIBLE"
  },
  "mutual": {
    "score": 73.48,
    "eligibility": "ELIGIBLE",
    "status": "COMPLETED"
  },
  "breakdown": {
    "matched": 6,
    "partiallyMatched": 2,
    "notMatched": 1,
    "unknown": 1
  },
  "algorithmVersion": "1.0.0",
  "calculatedAt": "2026-12-05T00:00:00Z"
}
```

This is an illustrative response. A production response must also enforce field-level visibility: a requester should not receive the other member's private preference details merely because they are included in a mutual calculation.

### **8.6 Example: criterion explanation**

```
{
  "fieldCode": "EDUCATION_LEVEL",
  "category": "EDUCATION",
  "outcome": "MATCH",
  "weight": 25,
  "normalizedScore": 1.0,
  "scoreContribution": 25,
  "reasonCode": "EDUCATION_REQUIREMENT_SATISFIED",
  "displayMessage": "Education requirement satisfied"
}
```

Use reason codes for business logic. Display messages should be generated through a presentation layer, allowing localization and privacy filtering.

## **9. Frontend requirements — React + TypeScript**

Suggested folder structure:

```
06.Matching/
├── api/
│   ├── matchingApi.ts
│   ├── recommendationApi.ts
│   ├── matchExplanationApi.ts
│   └── matchingConfigurationApi.ts
│
├── components/
│   ├── CompatibilityScore/
│   ├── MutualCompatibility/
│   ├── MatchBreakdown/
│   ├── MatchCategory/
│   ├── MatchCriterion/
│   ├── MatchStatus/
│   ├── CoverageIndicator/
│   ├── RecommendationCard/
│   └── MatchExplanation/
│
├── hooks/
│   ├── useMatching.ts
│   ├── useMatchResults.ts
│   ├── useRecommendations.ts
│   └── useMatchExplanation.ts
│
├── pages/
│   ├── MyMatchesPage.tsx
│   ├── RecommendedMatchesPage.tsx
│   ├── MatchDetailsPage.tsx
│   ├── MutualCompatibilityPage.tsx
│   └── MatchingHistoryPage.tsx
│
├── types/
│   ├── matching.types.ts
│   ├── matchResult.types.ts
│   └── recommendation.types.ts
│
└── utils/
    ├── scoreFormatter.ts
    └── matchExplanationFormatter.ts
```

### **9.1 Member-facing screens**

1. My Matches.
2. Recommended Matches.
3. Mutual Compatibility.
4. Match Details.
5. Compatibility Explanation.
6. Matching History.
7. Recommendation Settings.

### **9.2 Match result card**

**Illustrative recommended match**

(illustration: AI Professional Headshot Generator | Adobe Firefly)

**Candidate A**

27 years · Hyderabad · Master's

Eligible

# **82%**

Illustrative compatibility score

**Compatibility breakdown**

Basic

100%

Education

100%

Career

75%

Location

60%

Lifestyle

85%

Illustrative UI values; actual scores and categories must come from the Matching API.

### **9.3 Match details screen**

The detail page should show:

**A. Overall compatibility**

- Directional score.
- Reverse score, if permitted.
- Mutual score.
- Eligibility.
- Coverage.
- Calculation date.

**B. Matched criteria**

- Criteria satisfied.
- Category.
- Authorized explanation.

**C. Partial matches**

- Criteria partially satisfied.
- Explanation of the partial result.

**D. Unmatched criteria**

- Criteria not satisfied.
- Explain only information the viewer is allowed to see.

**E. Unknown criteria**

- Information unavailable or undisclosed.
- Explain that the criterion could not be evaluated.

**F. Actions**

- View profile.
- Shortlist.
- Send interest.
- Report or block.
- Request matchmaker review, if permitted.

Matching should not directly own these actions. Integrate with the appropriate bricks.

### **9.4 Frontend behaviour**

- Use React Query for server state.
- Show pending, completed, incomplete and failed calculations distinctly.
- Do not calculate compatibility in the browser.
- Display the algorithm's returned explanation.
- Do not show an eligibility badge based only on a score.
- Hide unauthorized criteria and explanations.
- Refresh stale results when a recalculation is available.
- Prevent duplicate evaluation requests through request idempotency.
- Provide empty states when the member has no active preferences.
- Show an explanation when mutual compatibility is unavailable.
- Support accessible labels and localized score descriptions.

## **10. Algorithm and property-level configuration**

Matching should allow the platform to configure its scoring behaviour without changing application code for every weight adjustment.

### **10.1 Configuration hierarchy**

```
Platform Matching Policy
          |
          v
Platform Algorithm Version
          |
          v
Tenant Allowed Configuration
          |
          v
Branch Allowed Configuration
          |
          v
Effective Matching Configuration
          |
          v
Matching Evaluation
```

Recommended rules:

- Platform owns the scoring algorithm framework.
- Platform publishes the approved algorithm versions.
- Tenants may select from approved algorithms if the platform permits.
- Tenants may configure allowed weights within platform-defined limits.
- Branches may use tenant-approved configurations.
- Branches cannot change the evaluator code.
- No tenant may bypass platform privacy or eligibility restrictions.

### **10.2 Matching configuration properties**

| Property             | Purpose                        |
| -------------------- | ------------------------------ |
| AlgorithmCode        | Stable algorithm identifier    |
| AlgorithmVersion     | Version number                 |
| ScoringMethod        | Weighted, rule-based or hybrid |
| CategoryCode         | Category identifier            |
| CategoryWeight       | Category weight                |
| FieldCode            | Criterion identifier           |
| FieldWeight          | Criterion weight               |
| EvaluatorType        | Evaluation implementation      |
| PartialMatchStrategy | How partial matches score      |
| UnknownDataPolicy    | How missing data is handled    |
| IsEnabled            | Whether criterion is evaluated |
| IsSensitive          | Sensitive-data classification  |
| ScoreBand            | Presentation classification    |
| EffectiveFrom / To   | Validity                       |
| ConfigurationVersion | Configuration version          |

### **10.3 Configuration validation**

Before publishing a new algorithm:

1. All enabled fields must have valid evaluators.
2. All evaluator types must be approved.
3. Weights must be within permitted limits.
4. Category and field weight rules must be consistent.
5. Missing-data policies must be defined.
6. Must-have eligibility rules must be valid.
7. No forbidden sensitive fields may contribute to scores.
8. The algorithm must pass sample test cases.
9. The algorithm must have an explanation strategy.
10. The configuration snapshot must be immutable after publication.

### **10.4 Algorithm versioning**

Example:

| Version | Change                             | Status    |
| ------- | ---------------------------------- | --------- |
| 1.0.0   | Initial weighted scoring           | Published |
| 1.1.0   | Adjusted education evaluator       | Published |
| 1.2.0   | Added location partial matching    | Draft     |
| 2.0.0   | Changed mutual scoring methodology | Draft     |

Every stored result must identify the exact version used.

When a new algorithm is published:

- Existing historical scores remain unchanged.
- New evaluations use the new version.
- Recalculation can run in the background.
- The old and new results can be compared.
- The member-facing UI should not silently present an old score as current.
- Recalculation failures must not destroy the last valid result.

## **11. Background processing and recalculation**

Matching may involve a large number of possible member pairs. Do not calculate every possible pair synchronously during profile creation or preference updates.

### **11.1 Recommended architecture**


### **11.2 Recalculation strategy**

Recalculate only affected results.

Examples:

- Member A changes profile: recalculate affected pairs involving A.
- Member A publishes new preferences: recalculate A's outgoing and incoming directional evaluations.
- Algorithm version changes: schedule a controlled recalculation of affected pairs.
- Member B becomes suspended: invalidate results involving B.
- Member B changes privacy: immediately re-evaluate whether results may be displayed.

Use batching, concurrency limits and prioritization.

Suggested job priorities:

1. Explicit user-requested evaluation.
2. Matchmaker-requested evaluation.
3. New candidate recommendation.
4. Profile or preference event recalculation.
5. Full algorithm-version migration/recalculation.

### **11.3 Idempotency**

A recalculation job should have a stable idempotency key based on:

```
MemberAId
+ MemberBId
+ ProfileVersionA
+ ProfileVersionB
+ PreferenceVersionA
+ PreferenceVersionB
+ AlgorithmVersion
```

This prevents duplicate processing for identical source versions.

### **11.4 Result freshness**

A result is current only when its source versions still match the applicable versions.

Use these statuses:

- `CURRENT`
- `STALE`
- `INVALIDATED`
- `INCOMPLETE`
- `FAILED`

Do not silently show a stale score as a newly calculated result.

### **11.5 Recommendation generation**

Matching may generate recommendation candidates using:

- Mutual eligibility.
- Mutual score.
- Score coverage.
- Profile freshness.
- Recommendation history.
- Dismissed candidates.
- Existing interests and interactions, where product policy permits.
- Candidate privacy and discoverability.

Avoid repeatedly recommending the same candidate when a member has already dismissed them, unless there is a meaningful change and the recommendation policy allows reconsideration.

Recommendation ordering must be deterministic for a given algorithm version and source snapshot, subject to any documented freshness or diversity rules.

## **12. Permissions and authorization**

Matching must use permission-based access together with member ownership, delegation and tenant scope.

### **12.1 Suggested permissions**

| Permission                      | Purpose                                |
| ------------------------------- | -------------------------------------- |
| MATCHING.VIEW                   | View authorized match results          |
| MATCHING.EVALUATE               | Execute an evaluation                  |
| MATCHING.EVALUATE.MUTUAL        | Execute mutual evaluation              |
| MATCHING.BATCH                  | Execute batch evaluation               |
| MATCHING.RECOMMENDATIONS.VIEW   | View recommendations                   |
| MATCHING.RECOMMENDATIONS.MANAGE | Manage recommendation settings         |
| MATCHING.EXPLANATION.VIEW       | View permitted explanations            |
| MATCHING.HISTORY.VIEW           | View calculation history               |
| MATCHING.RECALCULATE            | Request recalculation                  |
| MATCHING.CONFIG.VIEW            | View scoring configuration             |
| MATCHING.CONFIG.MANAGE          | Manage draft configuration             |
| MATCHING.CONFIG.PUBLISH         | Publish algorithm versions             |
| MATCHING.OVERRIDE.REQUEST       | Request human review                   |
| MATCHING.OVERRIDE.REVIEW        | Review override requests               |
| MATCHING.AUDIT.VIEW             | View matching audit records            |
| MATCHING.MATCHMAKER.EVALUATE    | Evaluate assigned members              |
| MATCHING.TENANT.REPORT.VIEW     | View permitted tenant matching reports |

### **12.2 Actor access rules**

**Member**

- Can view their own permitted match results and recommendations.
- Can view only explanations authorized for them.
- Cannot access another member's private preferences.
- Cannot change algorithm weights or scoring results.
- Can request recalculation where permitted.

**Parent / Guardian**

- Can access matching information only through active delegation.
- Must respect delegation permissions and expiry.
- Cannot assume access to all preference details or explanations.

**Matchmaker**

- Can evaluate assigned members.
- Can view permitted directional and mutual compatibility information.
- Can request human review.
- Cannot change calculated scores.
- Cannot access unassigned members without authorization.

**Tenant Administrator**

- Can manage tenant-allowed configuration.
- Cannot change platform evaluator logic.
- Cannot view private member information merely because they administer a tenant.

**Branch User**

- Can view matching information within authorized branch scope.
- Cannot bypass member consent or cross-tenant access rules.

**Platform Administrator**

- Can publish approved algorithms and manage global configuration.
- Privileged access to personal matching data must be explicitly authorized and audited.

## **13. Security, privacy and responsible scoring**

Matching can process sensitive matrimonial information. It requires stronger safeguards than an ordinary recommendation engine.

### **13.1 Mandatory privacy requirements**

1. Do not expose private Profile fields through Matching APIs.
2. Do not expose one member's complete Preferences to another member.
3. Separate calculation permission from explanation-view permission.
4. Respect profile discoverability and block relationships.
5. Apply tenant isolation.
6. Protect stored score explanations and calculation snapshots.
7. Avoid sensitive values in application logs.
8. Encrypt sensitive stored information.
9. Audit privileged calculations and administrative access.
10. Recheck visibility before returning historical results.
11. Invalidate results when relevant privacy or account restrictions change.
12. Do not allow score endpoints to be used to enumerate other members.

### **13.2 Sensitive criteria**

Fields such as religion, caste, community, health-related information and other sensitive personal attributes require special handling.

Requirements:

- Never infer sensitive attributes from names, photos, location, language or other indirect data.
- Evaluate only explicitly supplied and permitted information.
- Require applicable member choice and platform authorization.
- Apply relevant legal and privacy requirements.
- Keep sensitive criteria disabled unless the platform explicitly approves their use.
- Do not allow arbitrary tenant-created sensitive evaluators.
- Restrict explanations so they do not disclose another member's confidential preferences.
- Record which approved fields influenced a score.

### **13.3 Explainability**

Every calculated score must be reproducible and explainable.

The system must be able to answer:

- Which criteria were evaluated?
- Which profile version was used?
- Which preference version was used?
- Which algorithm version was used?
- What weights were applied?
- Which criteria matched?
- Which criteria did not match?
- Which data was unknown?
- Why was the candidate marked ineligible?
- Why did the score change after recalculation?

Do not present a score as a guarantee of relationship success, personality compatibility or future marital outcomes.

### **13.4 Abuse prevention**

- Rate-limit individual and batch evaluations.
- Restrict candidate ID enumeration.
- Prevent repeated score probing against unauthorized members.
- Restrict batch sizes by permission and subscription.
- Prevent unauthorized algorithm configuration changes.
- Validate all inputs and evaluator outputs.
- Audit unusual evaluation patterns.

## **14. Performance and non-functional requirements**

These are initial targets to validate under load.

| Requirement                 | Proposed target                                 |
| --------------------------- | ----------------------------------------------- |
| Single pair evaluation      | P95 under 500 ms                                |
| Mutual evaluation           | P95 under 1 second                              |
| Existing result retrieval   | P95 under 300 ms                                |
| Explanation retrieval       | P95 under 300 ms                                |
| Recommendation retrieval    | P95 under 500 ms                                |
| Batch processing            | Background, configurable batch size             |
| Calculation consistency     | Deterministic for identical inputs and versions |
| Event processing            | Idempotent                                      |
| Recommendation availability | 99.9% monthly target                            |
| Recalculation recovery      | Automatic retry and resumable jobs              |

Additional requirements:

- Support cancellation tokens.
- Use asynchronous processing for large batches.
- Avoid N+1 Profile and Preferences calls.
- Fetch criteria and candidate values in batches.
- Cache immutable algorithm versions.
- Do not cache sensitive pair results without access-aware keys.
- Keep calculation and recommendation generation independently scalable.
- Monitor calculation duration and queue depth.
- Track stale-result percentage.
- Track evaluator failures.
- Support historical result reconstruction.

### **14.1 Suggested database indexes**

| Entity                     | Index                                           |
| -------------------------- | ----------------------------------------------- |
| MatchResult                | Unique canonical `(MemberAId, MemberBId)`       |
| MatchResult                | `(MemberAId, CalculatedAt DESC)`                |
| MatchResult                | `(MemberBId, CalculatedAt DESC)`                |
| DirectionalMatchResult     | `(SourceMemberId, CandidateMemberId)`           |
| DirectionalMatchResult     | `(PreferenceVersionId, ProfileVersionId)`       |
| MatchCriterionResult       | `(DirectionalMatchResultId, FieldCode)`         |
| MatchingRequest            | `(Status, CreatedAt)`                           |
| MatchingRecalculationJob   | `(Status, NextRetryAt)`                         |
| MatchRecommendation        | `(MemberId, RecommendationStatus, GeneratedAt)` |
| MatchingAlgorithmVersion   | Unique `(VersionNumber)`                        |
| MatchingFieldConfiguration | `(AlgorithmVersionId, FieldCode)`               |

Use a unique canonical pair constraint and ensure directional records are associated with the correct source and candidate members.

## **15. Acceptance criteria**

These are proposed acceptance tests for the Matching brick.

| ID      | Acceptance criterion                                                            |
| ------- | ------------------------------------------------------------------------------- |
| MAT-001 | Authorized users can request one-way matching.                                  |
| MAT-002 | Authorized users can request reverse matching.                                  |
| MAT-003 | Authorized users can request mutual matching.                                   |
| MAT-004 | Each direction uses the correct member's preferences.                           |
| MAT-005 | Must-have criteria are evaluated independently of preferred scoring.            |
| MAT-006 | A confirmed must-have failure produces an ineligible result.                    |
| MAT-007 | Excluded criteria are evaluated according to configured rules.                  |
| MAT-008 | Preferred criteria contribute according to their weights.                       |
| MAT-009 | Acceptable criteria are evaluated without an unintended scoring bonus.          |
| MAT-010 | Informational criteria do not affect the score.                                 |
| MAT-011 | Disabled criteria are not evaluated.                                            |
| MAT-012 | Missing data is distinguished from a confirmed mismatch.                        |
| MAT-013 | Not-disclosed information is represented separately.                            |
| MAT-014 | Numeric ranges are evaluated correctly.                                         |
| MAT-015 | Education hierarchy uses approved equivalency mappings.                         |
| MAT-016 | Income comparisons use approved currency normalization.                         |
| MAT-017 | Location evaluation uses approved geographic data.                              |
| MAT-018 | Horoscope evaluation is optional and configurable.                              |
| MAT-019 | Weighted scoring is deterministic for identical inputs.                         |
| MAT-020 | Zero applicable weight returns an insufficient-data result.                     |
| MAT-021 | Coverage is calculated and returned independently of score.                     |
| MAT-022 | Mutual score is calculated only when both directions are sufficiently complete. |
| MAT-023 | Mutual eligibility reflects both directional eligibility states.                |
| MAT-024 | Each result records its algorithm version.                                      |
| MAT-025 | Each result records its source Profile and Preference versions.                 |
| MAT-026 | Published algorithms cannot be modified.                                        |
| MAT-027 | Recalculation preserves previous historical results.                            |
| MAT-028 | Duplicate recalculation events do not create duplicate results.                 |
| MAT-029 | Profile changes trigger relevant recalculation.                                 |
| MAT-030 | Preference changes trigger relevant recalculation.                              |
| MAT-031 | Privacy changes invalidate or restrict affected results immediately.            |
| MAT-032 | Suspended members cannot appear in new recommendations.                         |
| MAT-033 | Unauthorized users cannot view private preference information.                  |
| MAT-034 | Matchmakers can evaluate only assigned members.                                 |
| MAT-035 | Tenant boundaries are enforced.                                                 |
| MAT-036 | Explanations contain approved reason codes.                                     |
| MAT-037 | Human overrides never rewrite original calculated scores.                       |
| MAT-038 | Recommendations respect dismissed and previously viewed states.                 |
| MAT-039 | Matching works when recommendation delivery is unavailable.                     |
| MAT-040 | Failed background jobs can be retried and monitored.                            |

### **15.1 Additional edge cases**

Test these before production:

- One member has preferences but the other member has none.
- Both members have no active preferences.
- One member's preferences are paused during evaluation.
- One member changes preferences while a batch job is running.
- A ProfileVersion changes between directional calculations.
- One direction is eligible and the other is ineligible.
- A candidate has unknown values for every preferred criterion.
- All preferred criteria are disabled.
- A published algorithm is retired while old jobs are queued.
- A member is blocked after a score has been calculated.
- A member withdraws profile discoverability.
- A currency conversion rate is unavailable.
- A lookup value is retired.
- A matchmaker loses assignment during a calculation.
- An algorithm update changes the result for an existing pair.
- Two background workers attempt the same recalculation.
- A recommendation is generated but the candidate becomes unavailable before delivery.
- A historical result is requested after one member closes their account.

## **16. Jira implementation breakdown**

I recommend creating these stories under your existing `SCRUM` project.

| Story ID | Summary                                 | Scope                                   |
| -------- | --------------------------------------- | --------------------------------------- |
| MAT-01   | Create Matching Domain Model            | Entities, enums, value objects          |
| MAT-02   | Implement Matching Database             | EF Core configurations and migrations   |
| MAT-03   | Implement Matching Request Lifecycle    | Request creation and execution status   |
| MAT-04   | Implement Profile Integration           | Read Profile data and versions          |
| MAT-05   | Implement Preferences Integration       | Read active PreferenceVersions          |
| MAT-06   | Implement Criterion Evaluator Framework | Evaluator registry and contracts        |
| MAT-07   | Implement Numeric Range Evaluator       | Age, height and income                  |
| MAT-08   | Implement Lookup Evaluator              | Education, occupation, marital status   |
| MAT-09   | Implement Multi-Select Evaluator        | Languages, diet and other collections   |
| MAT-10   | Implement Location Evaluator            | City, region and geographic matching    |
| MAT-11   | Implement Missing Data Policies         | Unknown, undisclosed and not applicable |
| MAT-12   | Implement Must-Have Eligibility         | Hard eligibility evaluation             |
| MAT-13   | Implement Weighted Scoring Engine       | Criterion and category scoring          |
| MAT-14   | Implement Score Coverage                | Evaluated criteria coverage             |
| MAT-15   | Implement Directional Matching          | A → B and B → A                         |
| MAT-16   | Implement Mutual Matching               | Mutual score and eligibility            |
| MAT-17   | Implement Match Explanations            | Criterion results and reason codes      |
| MAT-18   | Implement Algorithm Versioning          | Draft, publish and retire               |
| MAT-19   | Implement Matching Configuration        | Field and category weights              |
| MAT-20   | Implement Match Result History          | Historical results and source versions  |
| MAT-21   | Implement Recalculation Jobs            | Event-based recalculation               |
| MAT-22   | Implement Matching Event Consumers      | Profile, Preferences and Member events  |
| MAT-23   | Implement Recommendation Engine         | Candidate recommendation generation     |
| MAT-24   | Implement Recommendation Management     | Viewed, dismissed and expired           |
| MAT-25   | Implement Matching APIs                 | Evaluation and result endpoints         |
| MAT-26   | Implement Matching Security             | Permissions and tenant isolation        |
| MAT-27   | Implement Matchmaker Matching           | Assigned-member workflows               |
| MAT-28   | Implement Member Matching UI            | My Matches and recommendations          |
| MAT-29   | Implement Compatibility Details UI      | Scores and explanations                 |
| MAT-30   | Implement Matching Administration UI    | Algorithm configuration                 |
| MAT-31   | Implement Human Review Workflow         | Override request and decision           |
| MAT-32   | Implement Matching Audit                | Calculation and configuration audit     |
| MAT-33   | Implement Matching Integration Tests    | Cross-brick scenarios                   |
| MAT-34   | Implement Matching Performance Tests    | Load and calculation performance        |

Stories above 8–13 story points should be split into smaller implementation stories.

## **17. Recommended MVP implementation phases**

**Phase 1 — Core Matching**

MVP foundation

- Matching domain model.
- Profile and Preferences integration.
- Basic criterion evaluators.
- Must-have eligibility.
- Weighted scoring engine.
- Directional compatibility.
- Score breakdown and explanation.

**Phase 2 — Mutual Matching**

- Reverse matching.
- Mutual compatibility calculation.
- Coverage calculation.
- Algorithm versioning.
- Historical calculation records.
- Matching result APIs.

**Phase 3 — Recommendations**

- Recommendation generation.
- Batch matching.
- Background recalculation.
- New candidate recommendations.
- Member recommendation screens.
- Matchmaker workflows.

**Phase 4 — Advanced Matching**

- Advanced location evaluation.
- Configurable partial-match strategies.
- Advanced algorithm administration.
- Human review workflows.
- Recommendation optimization.
- Matching analytics.

My recommendation is to complete directional and mutual matching before introducing sophisticated recommendation algorithms. First make the scoring transparent and reliable; then optimize which candidates are recommended.

## **18. Definition of Done**

A Matching feature is complete only when:

- Domain entities and business rules are implemented.
- Profile and Preferences integrations use appropriate contracts.
- Preference versions and Profile versions are recorded.
- Each criterion has a validated evaluator.
- Must-have eligibility is separate from compatibility scoring.
- Unknown and undisclosed values are handled correctly.
- Score calculation is deterministic and reproducible.
- Score coverage is calculated.
- Directional and mutual results are implemented.
- Algorithm configuration is versioned and immutable after publishing.
- Match explanations are generated from structured reason codes.
- Historical calculations are preserved.
- Recalculation is idempotent and recoverable.
- Recommendations respect privacy and eligibility.
- Tenant and branch permissions are enforced.
- Frontend displays scores, eligibility and explanations separately.
- Unit, integration, security and performance tests pass.
- Monitoring and operational documentation are available.

## **19. Important architecture decisions to lock down**

These are the proposed defaults I recommend for your platform.

| Decision                  | Recommended approach                                      |
| ------------------------- | --------------------------------------------------------- |
| Initial algorithm         | Weighted rule-based scoring                               |
| Matching direction        | Calculate both directions independently                   |
| Mutual score              | Geometric mean                                            |
| Must-have criteria        | Hard eligibility gate                                     |
| Preferred criteria        | Weighted score                                            |
| Acceptable criteria       | Eligibility evaluation without default bonus              |
| Unknown values            | Configurable; neutral for preferred criteria              |
| Coverage                  | Separate from compatibility score                         |
| Algorithm configuration   | Versioned and immutable after publishing                  |
| Recalculation             | Background event-driven jobs                              |
| Historical results        | Preserve previous calculations                            |
| Recommendation generation | Based on mutual eligibility, score and coverage           |
| Human override            | Separate review record; never rewrite calculated score    |
| Search integration        | Search discovers candidates; Matching ranks and evaluates |
| Initial infrastructure    | PostgreSQL and background workers                         |

## **20. Overall relationship between bricks 03–06**

This is how Profile, Preferences, Search and Matching should work together.


The important boundary is:

- **Profile** describes the member.
- **Preferences** describes the desired partner.
- **Search** finds candidates.
- **Matching** evaluates and ranks candidates.

One further refinement: Search should not depend on Matching to decide basic eligibility, and Matching should not become the owner of candidate discovery. Each brick should remain independently usable.

**My strongest recommendation:** Implement Matching as a reusable scoring engine with pluggable criterion evaluators, immutable algorithm versions and explainable results. That will let you introduce new matching strategies later without rewriting your Profile, Preferences or Search modules.
