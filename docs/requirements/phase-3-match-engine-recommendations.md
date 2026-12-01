# Phase 3: Match Engine & Recommendations

> Hard filters + score + horoscope + matchmaker override

| Stories | Story points | Implemented | Bricks |
|----|----|----|----|
| 7 | 37 | 7 of 7 | 06.Matching, 04.Preferences, 03.Profile, 12.Matchmaker |

## 1. Goal

Recommend the most compatible profiles every day with an explainable score, combining two-way hard filters, weighted compatibility, optional horoscope matching and matchmaker overrides.

## 2. Journey steps

1. Match Engine (Hard Filters + Score + Horoscope + Override)
2. Personalized Recommendations

## 3. End-to-end flow

Profile published or preferences changed -> candidate pool -> eligibility (status, privacy, blocks) -> two-way Must Have rules -> weighted score (Age 15, Location 15, Education 10, Career 15, Income 10, Lifestyle 10, Family 10, Preferences 10, Horoscope 5) -> matchmaker overrides -> top N recommendations with explanations.

## 4. Actors

| Actor | Role in this phase |
|----|----|
| Member | Receives daily recommendations |
| Matchmaker | Adds or removes candidates |
| Platform admin | Tunes weights and rule sets |
| System | Recalculates on schedule and on change |

## 5. Portals and screens

| Portal | Screens |
|----|----|
| Public Portal | Matches with score and reasons |
| Data Entry Portal | Curate and override matches |
| Metadata Portal | Scoring weights and rule sets |

## 6. User stories

| ID | Story | Priority | Points | Portal | Epic | Jira | Status |
|----|----|----|----|----|----|----|----|
| JP3-01 | **Apply two-way hard filters**: As a member, I want only candidates who meet both our must-haves, so that recommendations are realistic. | P0 | 5 | Public | EPIC-13 Matching Engine | [SCRUM-147](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-147) | Implemented |
| JP3-02 | **Score compatibility with configurable weights**: As a member, I want candidates ranked by compatibility, so that the best fits come first. | P0 | 8 | Public | EPIC-13 Matching Engine | [SCRUM-148](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-148) | Implemented |
| JP3-03 | **Match horoscopes**: As a member who opted in, I want horoscope compatibility considered, so that my family's expectations are met. | P2 | 8 | Public | EPIC-13 Matching Engine | [SCRUM-149](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-149) | Implemented |
| JP3-04 | **Override matches as a matchmaker**: As a matchmaker, I want to add or remove a candidate with a note, so that my judgement is applied. | P1 | 5 | Data Entry | EPIC-16 CRM & Matchmaker Operations | [SCRUM-150](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-150) | Implemented |
| JP3-05 | **Receive daily recommendations**: As a member, I want fresh recommendations every day, so that I keep discovering people. | P0 | 5 | Public | EPIC-13 Matching Engine | [SCRUM-151](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-151) | Implemented |
| JP3-06 | **See why a profile was recommended**: As a member, I want to see why a profile was recommended, so that I trust the suggestions. | P2 | 3 | Public | EPIC-13 Matching Engine | [SCRUM-152](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-152) | Implemented |
| JP3-07 | **Tune scoring weights**: As a platform admin, I want to change weights without a release, so that we can improve matching. | P1 | 3 | Metadata | EPIC-18 Administration & Reporting | [SCRUM-153](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-153) | Implemented |

## 7. Acceptance criteria

### JP3-01 Apply two-way hard filters

- **Given** a candidate fails my Must Have age range **when** matching runs **then** the candidate is not recommended.

### JP3-02 Score compatibility with configurable weights

- **Given** weights are configured **when** a candidate matches age, location and career **then** the score equals the sum of those weights.

### JP3-03 Match horoscopes

- **Given** both members opted in **when** matching runs **then** the horoscope score is included.

### JP3-04 Override matches as a matchmaker

- **Given** I add a candidate with a note **when** the member opens matches **then** the candidate appears marked Recommended by your matchmaker.

### JP3-05 Receive daily recommendations

- **Given** the nightly job ran **when** I open Matches **then** I see today's recommendations.

### JP3-06 See why a profile was recommended

- **Given** I open a recommendation **when** I tap Why **then** I see matched and missed criteria.

### JP3-07 Tune scoring weights

- **Given** I change the Location weight **when** I save **then** the next recalculation uses the new weight.

## 8. Functional requirements

| ID | Requirement |
|----|----|
| FR-P3-01 | Two-way hard filters from both members' Must Have preferences. |
| FR-P3-02 | Configurable weights per dimension, edited in the Metadata Portal. |
| FR-P3-03 | Horoscope compatibility when both members opt in and the tenant enables it. |
| FR-P3-04 | Matchmaker overrides with a note. |
| FR-P3-05 | Daily recalculation job plus recalculation on profile or preference change. |
| FR-P3-06 | Explanation of matched and missed criteria for each recommendation. |

## 9. Business rules

| ID | Rule |
|----|----|
| BR-P3-01 | Never recommend blocked, paused, married, suspended or unpublished members. |
| BR-P3-02 | Never re-recommend a rejected candidate. |
| BR-P3-03 | Scores are deterministic and unit-tested. |

## 10. API endpoints

- `GET /api/matching/recommendations`
- `POST /api/matching/recommendations/{candidateUserId}/dismiss`
- `GET /api/matching/members/{memberUserId}/recommendations`
- `GET/POST /api/matching/overrides, DELETE /api/matching/overrides/{id}`
- `GET/PUT /api/matching/weights`
- `POST /api/matching/recalculate`

## 11. Domain events

`MatchRecommendationCreated`

## 12. Out of scope for this phase

- Machine-learning ranking

## 13. Open questions

- [ ] Horoscope method: implemented as Dina koota on the 27 birth stars (pass or fail, worth the Horoscope weight); confirm with the business or move to full guna milan with a minimum score?
- [ ] Recommendations per day per plan: one platform-wide daily limit (default 20) set in the Metadata Portal; should limits differ per plan?
- [ ] Cross-tenant matching: the candidate pool is every published profile until tenant resolution (JP7-06) lands; should bureaus be isolated?

## 14. Brick details

- [06.Matching](../../src/Bricks/06.Matching/REQUIREMENTS.md)
- [04.Preferences](../../src/Bricks/04.Preferences/REQUIREMENTS.md)
- [03.Profile](../../src/Bricks/03.Profile/REQUIREMENTS.md)
- [12.Matchmaker](../../src/Bricks/12.Matchmaker/REQUIREMENTS.md)
