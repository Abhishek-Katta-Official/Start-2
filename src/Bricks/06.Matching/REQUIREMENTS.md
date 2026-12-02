# Matching Engine - Requirements

**Brick:** 06.Matching (Discovery & Matching)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `matching`
**MVP:** Hard rules, weighted scoring, recommendations, matchmaker overrides. Horoscope matching and explanations in V1.
**Last updated:** 2026-12-02

## 1. Purpose

Find the most compatible profiles: eligibility filter, hard rules, weighted compatibility scoring, optional horoscope match and matchmaker overrides, producing explained recommendations.

## 2. Actors

| Actor | Responsibility |
|----|----|
| Member | Receives recommendations |
| Matchmaker | Overrides and curates matches |
| Super Admin | Tunes weights and rule sets |
| System | Scheduled recalculation |

## 3. Portal usage

| Portal | Usage |
|----|----|
| Public Portal | Recommendations with score and reasons |
| Data Entry Portal | Review, override and send curated matches |
| Metadata Portal | Rule sets and scoring weights |

## 4. User stories

| ID | Story | Priority |
|----|----|----|
| US-06-01 | As a member, I want daily recommendations that fit my preferences so that I don't have to search manually. | P0 |
| US-06-02 | As a member, I want to see why a profile was recommended so that I trust the suggestions. | P2 |
| US-06-03 | As a matchmaker, I want to add or remove candidates with a note so that my judgement is applied. | P1 |
| US-06-04 | As a super admin, I want to change scoring weights without a release so that we can tune matching. | P1 |

## 5. Acceptance criteria

**US-06-01 Recommendations**

- **Given** two members fail each other's Must Have rules **when** matching runs **then** neither is recommended to the other.
- **Given** weights are Age 15, Location 15, Education 10, Career 15, Income 10, Lifestyle 10, Family 10, Preferences 10, Horoscope 5 **when** a candidate matches age, location and career only **then** the score is 45.

## 6. Functional requirements

| ID | Requirement |
|----|----|
| FR-06-01 | Pipeline: Candidate -> Eligibility filter -> Hard rules (age, gender, marital status, location, membership/visibility) -> Compatibility scoring -> Weighted score -> Recommendation. |
| FR-06-02 | Scoring dimensions: education, career, income, lifestyle, family, preferences, horoscope. |
| FR-06-03 | Weights and rule sets are configuration (Metadata portal), never hard-coded. |
| FR-06-04 | Two-way matching: both members' Must Have rules apply. |
| FR-06-05 | Horoscope compatibility when both members opted in and the tenant enables it. |
| FR-06-06 | Matchmaker overrides (add or remove) with notes, visible only within the tenant. |
| FR-06-07 | Match explanation listing matched and missed criteria. |
| FR-06-08 | Recalculate on schedule (Hangfire) and on PreferencesChanged / ProfileUpdated. |

## 7. Business rules

| ID | Rule |
|----|----|
| BR-06-01 | Never recommend blocked, paused, married, suspended or deleted members. |
| BR-06-02 | Never re-recommend a profile the member rejected. |
| BR-06-03 | Scoring is deterministic and unit-tested. |

## 8. Domain model

**Aggregate root:** MatchRecommendation

| Entity | Table |
|----|----|
| MatchScoringSettings (weights per dimension, horoscope switch, daily limit) | matching.MatchScoringSettings |
| MatchRecommendation (score, max score, source, matched and missed criteria, matchmaker note, status) | matching.MatchRecommendations |
| MatchOverride (Include or Exclude with a note) | matching.MatchOverrides |
| MatchCandidate (scaffold, unused) | matching.MatchCandidates |

### State machine

```
Candidate -> Evaluated -> Eligible -> Scored -> Recommended -> Viewed -> Shortlisted -> InterestSent -> Connected
Also: Rejected, Expired, Blocked, Hidden, Withdrawn
```

## 9. Domain events

| Direction | Events |
|----|----|
| Publishes | MatchRecommendationCreated |
| Consumes | PreferencesChanged, ProfilePublished, MemberStatusChanged, MemberBlocked |

## 10. Non-functional requirements

| ID | Requirement |
|----|----|
| NFR-06-01 | Full recalculation completes overnight. |
| NFR-06-02 | Single member recalculation under 5 s. |
| NFR-06-03 | Availability 99.9% or better. |
| NFR-06-04 | API P95 under 500 ms for normal operations; search P95 under 1 s. |
| NFR-06-05 | Encryption in transit and at rest. |
| NFR-06-06 | Tenant isolation is mandatory: tenant context comes from the authenticated identity, never from a client-supplied tenantId. |
| NFR-06-07 | Every administrative and matchmaker action is audited (actor, tenant, action, entity, old and new value, IP, user agent, correlation id). |
| NFR-06-08 | Privacy is member-controlled and enforced on the server. |
| NFR-06-09 | DPDP Act (India) and applicable privacy obligations; soft delete is not legal erasure, so a separate anonymization workflow is required. |
| NFR-06-10 | WCAG-oriented accessibility; OWASP-oriented security. |
| NFR-06-11 | Logs, metrics and traces through OpenTelemetry. |
| NFR-06-12 | Works on phone, tablet and laptop, in browsers and as Android / iOS apps. |

## 11. Jira traceability

- SDLC epic: [SCRUM-101 EPIC-13: Matching Engine](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-101) (Idea)
- Journey phases: [Phase 3 Match Engine & Recommendations](../../../docs/requirements/phase-3-match-engine-recommendations.md)

## 12. Open questions

- [ ] Horoscope method: Dina koota on birth stars is implemented; full guna milan with a minimum score?
- [ ] Recommendations per day per plan (today one platform-wide limit)?
- [ ] Can Bureau A members be recommended to Bureau B members (cross-tenant matching)?
- [ ] Should premium members get higher ranking?

## 13. Sources

- [Planning Business Model flow PHASE: 1](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278137) (local copy: `jira/confluence/1278137-planning-business-model-flow-phase-1.md`)
- [Planning Business Model flow PHASE: 2](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278162) (local copy: `jira/confluence/1278162-planning-business-model-flow-phase-2.md`)
- [ChatGPT Prompt for Epic Creation](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/491521) (local copy: `jira/confluence/491521-chatgpt-prompt-for-epic-creation.md`)
