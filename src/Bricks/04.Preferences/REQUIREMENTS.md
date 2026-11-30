# Preferences - Requirements

**Brick:** 04.Preferences (Identity & Member)
**Status:** Draft, derived from the platform diagram. Review and correct before implementation.
**Owner:** _TBD_
**Last updated:** 2026-11-30

## 1. Purpose

Capture what a member is looking for in a partner. Preferences drive search defaults and the match engine's hard filters.

## 2. Actors

- Member
- Matchmaker

## 3. Portal usage

| Portal | Usage |
|--------|-------|
| Public Portal | Set own partner preferences |
| Data Entry Portal | Set preferences for assisted members |
| Metadata Portal | Configure preference fields and which are hard filters |

## 4. User stories

| ID | Story |
|----|-------|
| US-04-01 | As a member, I want to set the age, height, religion and location I prefer. |
| US-04-02 | As a member, I want to mark some preferences as "must have" and others as "nice to have". |
| US-04-03 | As a matchmaker, I want to record the family's preferences after a meeting. |

## 5. Functional requirements

| ID | Requirement |
|----|-------------|
| FR-04-01 | Ranges: age, height, income. |
| FR-04-02 | Multi-select: religion, caste, mother tongue, education, occupation, location, marital status, diet. |
| FR-04-03 | Each preference is either a hard filter (must have) or a soft preference (adds to the score). |
| FR-04-04 | Suggest default preferences from the member's own profile. |

## 6. Business rules

| ID | Rule |
|----|------|
| BR-04-01 | Hard filters exclude candidates; soft preferences only change the score. |
| BR-04-02 | Preference values must come from master data. |

## 7. Non-functional requirements

| ID | Requirement |
|----|-------------|
| NFR-04-01 | Changing preferences refreshes recommendations within minutes. |
| NFR-04-02 | Works on mobile, tablet and laptop screens, as web and as Android / iOS apps. |
| NFR-04-03 | Tenant isolation, audit logging and subscription feature gates apply to every operation. |

## 8. Data

- PartnerPreference: Id, MemberId, Ranges, Selections, HardFilterKeys

## 9. Integration events

- Publishes `PreferencesChanged` (consumed by Matching).

## 10. Acceptance criteria

_Add Given / When / Then scenarios per user story._

## 11. Open questions

- [ ] Should members be able to save several preference sets?
