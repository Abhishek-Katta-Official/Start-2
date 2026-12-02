# Preferences - Requirements

**Brick:** 04.Preferences (Identity & Member)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `preference`
**MVP:** All preference groups with priority; hard filters feed Matching.
**Last updated:** 2026-12-02

## 1. Purpose

Capture what partner the member is looking for. Preferences set search defaults and drive the Matching Engine through priorities: Must Have (hard filter), Important and Preferred (scored).

## 2. Actors

| Actor | Responsibility |
|----|----|
| Member | Sets own preferences |
| Matchmaker | Records the family's preferences |

## 3. Portal usage

| Portal | Usage |
|----|----|
| Public Portal | Partner preferences step and edit screen |
| Data Entry Portal | Preferences for assisted members |
| Metadata Portal | Preference fields, value lists, default priorities |

## 4. User stories

| ID | Story | Priority |
|----|----|----|
| US-04-01 | As a member, I want to set age, height, location, education, career, income, religion, lifestyle and marital-status preferences so that I see relevant matches. | P0 |
| US-04-02 | As a member, I want to mark each preference as Must Have, Important or Preferred so that matching respects what matters most. | P0 |
| US-04-03 | As a member, I want to update my preferences at any time so that recommendations stay relevant. | P1 |

## 5. Acceptance criteria

**US-04-02 Preference priority**

- **Given** a member marks Age 27-32 as Must Have **when** matching runs **then** no candidate outside 27-32 is recommended.
- **Given** a member marks Location Hyderabad as Important **when** matching runs **then** candidates outside Hyderabad can appear but with a lower score.

## 6. Functional requirements

| ID | Requirement |
|----|----|
| FR-04-01 | Ranges: age, height, income. |
| FR-04-02 | Lists: countries, states, cities; education; occupation and industry; religion, community, caste, sub-caste; diet, smoking, drinking; marital status (Never Married, Divorced, Widowed, Separated, Any). |
| FR-04-03 | Family and horoscope preferences (optional, tenant-configurable). |
| FR-04-04 | Priority per preference: Must Have, Important, Preferred. |
| FR-04-05 | Suggest defaults from the member's own profile. |
| FR-04-06 | Raise an event when preferences change so recommendations refresh. |

## 7. Business rules

| ID | Rule |
|----|----|
| BR-04-01 | Store preferences relationally, not as one JSON document; JSONB only for controlled extension attributes. |
| BR-04-02 | Values must come from master data. |
| BR-04-03 | Must Have preferences exclude; Important and Preferred only change the score. |

## 8. Domain model

**Aggregate root:** MemberPreferences

| Entity | Table |
|----|----|
| MemberPreferences | preference.member_preferences |
| AgePreference | preference.age_preferences |
| LocationPreference | preference.location_preferences |
| EducationPreference, CareerPreference, IncomePreference | preference.education_preferences, preference.career_preferences, preference.income_preferences |
| LifestylePreference, FamilyPreference | preference.lifestyle_preferences, preference.family_preferences |
| ReligiousPreference, HoroscopePreference | preference.religious_preferences, preference.horoscope_preferences |

## 9. Domain events

| Direction | Events |
|----|----|
| Publishes | PreferencesChanged |
| Consumes | ProfilePublished |

## 10. Non-functional requirements

| ID | Requirement |
|----|----|
| NFR-04-01 | Recommendations refresh within 15 minutes of a change. |
| NFR-04-02 | Availability 99.9% or better. |
| NFR-04-03 | API P95 under 500 ms for normal operations; search P95 under 1 s. |
| NFR-04-04 | Encryption in transit and at rest. |
| NFR-04-05 | Tenant isolation is mandatory: tenant context comes from the authenticated identity, never from a client-supplied tenantId. |
| NFR-04-06 | Every administrative and matchmaker action is audited (actor, tenant, action, entity, old and new value, IP, user agent, correlation id). |
| NFR-04-07 | Privacy is member-controlled and enforced on the server. |
| NFR-04-08 | DPDP Act (India) and applicable privacy obligations; soft delete is not legal erasure, so a separate anonymization workflow is required. |
| NFR-04-09 | WCAG-oriented accessibility; OWASP-oriented security. |
| NFR-04-10 | Logs, metrics and traces through OpenTelemetry. |
| NFR-04-11 | Works on phone, tablet and laptop, in browsers and as Android / iOS apps. |

## 11. Jira traceability

- SDLC epic: [SCRUM-100 EPIC-12: Search & Preferences](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-100) (Idea)
- Journey phases: [Phase 1 Onboarding](../../../docs/requirements/phase-1-onboarding.md), [Phase 2 Matchmaking Path](../../../docs/requirements/phase-2-matchmaking-path.md), [Phase 3 Match Engine & Recommendations](../../../docs/requirements/phase-3-match-engine-recommendations.md)
- Existing Jira epic: [SCRUM-9 Profile Creation](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-9) with 133 stories.
- Profile wizard preference stories: [SCRUM-40](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-40), [SCRUM-41](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-41), [SCRUM-42](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-42), [SCRUM-43](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-43), [SCRUM-44](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-44), [SCRUM-45](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-45), [SCRUM-46](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-46), [SCRUM-47](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-47), [SCRUM-48](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-48), [SCRUM-49](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-49), [SCRUM-50](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-50)

## 12. Open questions

- [ ] Can a member keep several preference sets?
- [ ] Should premium members get stricter Must Have enforcement?

## 13. Sources

- [Profile Creation Requirements](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/2588673) (local copy: `jira/confluence/2588673-profile-creation-requirements.md`)
- [Planning Business Model flow PHASE: 2](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278162) (local copy: `jira/confluence/1278162-planning-business-model-flow-phase-2.md`)
