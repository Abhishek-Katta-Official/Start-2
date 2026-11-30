# Matching - Requirements

**Brick:** 06.Matching (Discovery & Matching)
**Status:** Draft, derived from the platform diagram. Review and correct before implementation.
**Owner:** _TBD_
**Last updated:** 2026-11-30

## 1. Purpose

The match engine: apply hard filters, score compatibility, check horoscope match and allow matchmaker overrides, to produce personalized recommendations.

## 2. Actors

- Member
- Matchmaker
- System (scheduled jobs)

## 3. Portal usage

| Portal | Usage |
|--------|-------|
| Public Portal | View recommendations and match score |
| Data Entry Portal | Review, override and send curated matches |
| Metadata Portal | Tune scoring weights and horoscope rules |

## 4. User stories

| ID | Story |
|----|-------|
| US-06-01 | As a member, I want daily recommendations that fit my preferences. |
| US-06-02 | As a member, I want to see why a profile was recommended. |
| US-06-03 | As a matchmaker, I want to override the engine and suggest a match I believe in. |
| US-06-04 | As a platform admin, I want to change scoring weights without a release. |

## 5. Functional requirements

| ID | Requirement |
|----|-------------|
| FR-06-01 | Step 1: apply both members' hard filters (two-way match). |
| FR-06-02 | Step 2: compute a compatibility score from soft preferences, with configurable weights. |
| FR-06-03 | Step 3: optional horoscope compatibility (e.g. guna matching) when both members opted in. |
| FR-06-04 | Step 4: matchmaker override to add or remove candidates with a note. |
| FR-06-05 | Generate recommendations on a schedule (Hangfire) and when preferences or profiles change. |
| FR-06-06 | Explain a match: list the matched criteria. |

## 6. Business rules

| ID | Rule |
|----|------|
| BR-06-01 | Never recommend blocked, paused, married or deleted members. |
| BR-06-02 | Do not recommend a profile the member already rejected. |
| BR-06-03 | Matchmaker overrides are visible only within the tenant. |

## 7. Non-functional requirements

| ID | Requirement |
|----|-------------|
| NFR-06-01 | Recommendation refresh for all members completes overnight. |
| NFR-06-02 | Scoring is deterministic and testable. |
| NFR-06-03 | Works on mobile, tablet and laptop screens, as web and as Android / iOS apps. |
| NFR-06-04 | Tenant isolation, audit logging and subscription feature gates apply to every operation. |

## 8. Data

- MatchCandidate: Id, MemberId, CandidateMemberId, Score, Reasons, Source (Engine / Matchmaker), Status

## 9. Integration events

- Consumes `PreferencesChanged`, `ProfileUpdated`, `MemberStatusChanged`.
- Publishes `RecommendationsGenerated` (consumed by Notification).

## 10. Acceptance criteria

_Add Given / When / Then scenarios per user story._

## 11. Open questions

- [ ] Which horoscope matching method and threshold?
- [ ] How many recommendations per day per plan?
