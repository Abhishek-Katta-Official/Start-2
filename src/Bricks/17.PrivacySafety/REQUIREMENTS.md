# Privacy & Safety - Requirements

**Brick:** 17.PrivacySafety (Trust & Platform)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `privacy`
**MVP:** Visibility settings, contact unlock, block, report, moderation queue, consent.
**Last updated:** 2026-12-12

## 1. Purpose

Protect sensitive personal and family information. Visibility is decided by viewer + owner + relationship + subscription + privacy setting + verification + block status + tenant policy.

## 2. Actors

| Actor | Responsibility |
|----|----|
| Member | Sets privacy, blocks, reports |
| Moderator | Handles reports |

## 3. Portal usage

| Portal | Usage |
|----|----|
| Public Portal | Privacy settings, block, report |
| Data Entry Portal | Moderation queue |
| Metadata Portal | Privacy defaults, abuse categories, consent texts |

## 4. User stories

| ID | Story | Priority |
|----|----|----|
| US-17-01 | As a member, I want to choose who sees my photos, contact details, income and horoscope. | P0 |
| US-17-02 | As a member, I want to block someone so that they can never contact me. | P0 |
| US-17-03 | As a moderator, I want to review reports and warn, suspend or ban members. | P1 |
| US-17-04 | As a member, I want a privacy centre for discoverability, photo, contact, online and last-seen audiences, my blocks and my consents (PS-15). | P0 |

## 5. Acceptance criteria

**Visibility**

- **Given** a member set photos to Accepted Connections **when** a non-connected member views the profile **then** photos are blurred.
- **Given** a member blocks another **when** either searches, matches or chats **then** they no longer see each other anywhere.

**PS-15 Privacy centre**

- **Given** a member sets discoverability to Hidden in the privacy centre **when** another member searches **then** the hidden member is not returned.

## 6. Functional requirements

| ID | Requirement |
|----|----|
| FR-17-01 | Field and photo visibility levels: Public, Registered Members, Verified Members, Shortlisted Members, Accepted Connections, Matchmaker Only, Private. |
| FR-17-02 | Contact unlock (plan feature + accepted interest). |
| FR-17-03 | Block and unblock. |
| FR-17-04 | Report profile or message with category; moderation cases with actions. |
| FR-17-05 | Consent capture and withdrawal (DPDP). |
| FR-17-06 | Data erasure / anonymization requests. |

## 7. Business rules

| ID | Rule |
|----|----|
| BR-17-01 | Blocking is mutual and immediate across Search, Matching, Interest and Chat. |
| BR-17-02 | Privacy is enforced on the server, never only in the UI. |
| BR-17-03 | Soft delete is not legal erasure. |
| BR-17-04 | The activity band other members see follows LastSeenVisibility, shared through IActivityVisibilityReader; preference changes publish PrivacyPreferencesChanged (PS-18). |

## 8. Domain model

**Aggregate root:** PrivacySettings

| Entity | Table |
|----|----|
| PrivacySetting | privacy.member_privacy_settings |
| Consent | privacy.consents |
| Block | privacy.blocks |
| Report | privacy.reports |
| ModerationCase | privacy.moderation_cases |
| ContactUnlock | privacy.contact_unlocks |
| VisibilityRule | privacy.visibility_rules |

## 9. Domain events

| Direction | Events |
|----|----|
| Publishes | MemberBlocked, MemberReported, MemberSuspended |
| Consumes | InterestAccepted, SubscriptionActivated |

## 10. Non-functional requirements

| ID | Requirement |
|----|----|
| NFR-17-01 | Reports acknowledged within 24 hours. |
| NFR-17-02 | Availability 99.9% or better. |
| NFR-17-03 | API P95 under 500 ms for normal operations; search P95 under 1 s. |
| NFR-17-04 | Encryption in transit and at rest. |
| NFR-17-05 | Tenant isolation is mandatory: tenant context comes from the authenticated identity, never from a client-supplied tenantId. |
| NFR-17-06 | Every administrative and matchmaker action is audited (actor, tenant, action, entity, old and new value, IP, user agent, correlation id). |
| NFR-17-07 | Privacy is member-controlled and enforced on the server. |
| NFR-17-08 | DPDP Act (India) and applicable privacy obligations; soft delete is not legal erasure, so a separate anonymization workflow is required. |
| NFR-17-09 | WCAG-oriented accessibility; OWASP-oriented security. |
| NFR-17-10 | Logs, metrics and traces through OpenTelemetry. |
| NFR-17-11 | Works on phone, tablet and laptop, in browsers and as Android / iOS apps. |

## 11. Jira traceability

- SDLC epic: [SCRUM-102 EPIC-14: Profile Verification & Privacy](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-102) (Idea)
- Journey phases: [Phase 4 Engagement](../../../docs/requirements/phase-4-engagement.md), [Phase 5 Connection](../../../docs/requirements/phase-5-connection.md), [Phase 7 Cross-cutting Platform](../../../docs/requirements/phase-7-cross-cutting-platform.md)
- Profile privacy stories: [SCRUM-51](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-51), [SCRUM-52](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-52), [SCRUM-53](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-53), [SCRUM-54](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-54), [SCRUM-55](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-55), [SCRUM-56](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-56)

## 12. Open questions

- [ ] Contact details: always hidden until interest accepted + unlock, or different rules for Premium/Elite?
- [ ] Automatic suspension after N reports?

## 13. Sources

- [Planning Business Model flow PHASE: 1](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278137) (local copy: `jira/confluence/1278137-planning-business-model-flow-phase-1.md`)
- [Planning Business Model flow PHASE: 2](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278162) (local copy: `jira/confluence/1278162-planning-business-model-flow-phase-2.md`)
- [Profile Creation Requirements](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/2588673) (local copy: `jira/confluence/2588673-profile-creation-requirements.md`)
