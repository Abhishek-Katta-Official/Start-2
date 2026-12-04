# Preferences - Requirements

**Brick:** 04.Preferences (Identity & Member)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `preference`
**MVP:** One preference set per member with criteria, importance modes, versions and explicit activation; Matching uses only the active published version.
**Last updated:** 2026-12-02

## 1. Purpose

Capture what partner the member is looking for as criteria with an importance (Must have, Preferred, Acceptable, Excluded, For reference). Criteria are edited in a draft and published as immutable versions that Search and Matching consume; Profile owns the member's own biodata and Matching owns scoring.

## 2. Actors

| Actor | Responsibility |
|----|----|
| Member | Sets and activates own preferences |
| Family delegate | Manages preferences with profile access |
| Matchmaker | Edits negotiable criteria for assisted members |
| Platform / bureau admin | Configures fields, limits and templates |

## 3. Portal usage

| Portal | Usage |
|----|----|
| Public Portal | Partner preferences step and edit screen |
| Data Entry Portal | Preferences for assisted members |
| Metadata Portal | Preference fields, value lists, default priorities |

## 4. User stories

| ID | Story | Priority |
|----|----|----|
| US-04-01 | As a member, I want to set partner criteria in every section and choose how important each one is so that matching respects what matters. | P0 |
| US-04-02 | As a member, I want my changes saved as a draft and used only after I activate them so that half-finished edits never affect my matches. | P0 |
| US-04-03 | As a member, I want to see versions and history and restore an earlier version so that I can undo changes. | P1 |
| US-04-04 | As a matchmaker, I want to edit an assisted member's negotiable criteria without changing what they marked non-negotiable. | P1 |
| US-04-05 | As an administrator, I want to configure labels, availability, modes and limits per platform, bureau and branch. | P1 |

## 5. Acceptance criteria

**PREF-14 Validation and conflicts**

- **Given** age Must have 25-30 and age Excluded 27 **when** the member activates **then** activation is blocked.
- **Given** minimum age 30 and maximum 24 **when** the member saves **then** the criterion is rejected.

**PREF-16 Activation and expiry**

- **Given** a member edits active preferences **when** matching runs **then** the published version is still used until activation.
- **Given** the end date passed **when** matching runs before the expiry job **then** the set is not used.

**PREF-18 Overrides**

- **Given** a branch turns off AGE **when** it saves **then** the configuration is rejected.

## 6. Functional requirements

| ID | Requirement |
|----|----|
| FR-04-01 | 52 standard fields in 8 sections: basic, religion and community, education, career and income, location, lifestyle, family, horoscope (off by default). |
| FR-04-02 | Each criterion has a mode, operator, values or range, weight (scored modes only), priority, negotiable flag and explicit No preference. |
| FR-04-03 | Draft, Active, Paused, Expired and Archived; activation publishes an immutable version; restoring copies a version into the draft. |
| FR-04-04 | Completion by section weights; optional sections never lower it. |
| FR-04-05 | Field configuration per platform, tenant and branch with revision history; lower levels only narrow. |
| FR-04-06 | Templates that add criteria to a draft without overwriting. |
| FR-04-07 | Change audit per criterion; events through an outbox with field codes only. |

## 7. Business rules

| ID | Rule |
|----|----|
| BR-04-01 | A blank criterion never rejects candidates; missing candidate data follows the field's unknown-data policy. |
| BR-04-02 | Contradictions (required and excluded, impossible must-haves, child without parent) block activation. |
| BR-04-03 | Changes that exclude more candidates need explicit confirmation; staff cannot change non-negotiable criteria. |
| BR-04-04 | Sensitive criteria (religion, community, caste, gotra) are private and need PREFERENCE.SENSITIVE.VIEW for staff. |
| BR-04-05 | Search and Matching use only an active, in-effect published version. |

## 8. Domain model

**Aggregate root:** PartnerPreference (PreferenceSet)

| Entity | Table |
|----|----|
| PartnerPreference | preference.PartnerPreferences |
| PreferenceVersion | preference.PreferenceVersions |
| PreferenceChangeAudit | preference.PreferenceChangeAudits |
| PreferenceFieldSetting | preference.PreferenceFieldSettings |
| PreferenceConfigurationRevision | preference.PreferenceConfigurationRevisions |
| PreferenceTemplate | preference.PreferenceTemplates |
| PreferenceOutboxMessage | preference.PreferenceOutboxMessages |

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
- Existing Jira epic: [SCRUM-9 Profile Creation](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-9) with 172 stories.
- Profile wizard preference stories: [SCRUM-40](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-40), [SCRUM-41](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-41), [SCRUM-42](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-42), [SCRUM-43](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-43), [SCRUM-44](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-44), [SCRUM-45](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-45), [SCRUM-46](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-46), [SCRUM-47](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-47), [SCRUM-48](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-48), [SCRUM-49](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-49), [SCRUM-50](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-50)

## 12. Open questions

- [ ] Can a member keep several preference sets?
- [ ] Should premium members get stricter Must Have enforcement?

## 13. Sources

- [Profile Creation Requirements](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/2588673) (local copy: `jira/confluence/2588673-profile-creation-requirements.md`)
- [Planning Business Model flow PHASE: 2](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278162) (local copy: `jira/confluence/1278162-planning-business-model-flow-phase-2.md`)
