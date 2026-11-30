# Profile - Requirements

**Brick:** 03.Profile (Identity & Member)
**Status:** Draft, derived from the platform diagram. Review and correct before implementation.
**Owner:** _TBD_
**Last updated:** 2026-11-30

## 1. Purpose

Store the member's biodata, photos and horoscope so other members and matchmakers can evaluate a match.

## 2. Actors

- Member
- Matchmaker
- Data Entry Operator

## 3. Portal usage

| Portal | Usage |
|--------|-------|
| Public Portal | Create and edit own profile, upload photos |
| Data Entry Portal | Enter biodata for assisted members |
| Metadata Portal | Configure profile sections, fields and required fields |

## 4. User stories

| ID | Story |
|----|-------|
| US-03-01 | As a member, I want to fill in my profile step by step so that it is not overwhelming. |
| US-03-02 | As a member, I want to upload photos and choose a main photo. |
| US-03-03 | As a data entry operator, I want to enter a full biodata from a paper form quickly. |
| US-03-04 | As a member, I want to see how complete my profile is. |

## 5. Functional requirements

| ID | Requirement |
|----|-------------|
| FR-03-01 | Sections: Basic, Religion & Community, Family, Education, Career, Lifestyle, About Me, Horoscope. |
| FR-03-02 | Flexible fields stored as JSONB so the Metadata Portal can add fields without code changes. |
| FR-03-03 | Upload up to N photos to Azure Blob Storage; choose a main photo; photos need moderation before going live. |
| FR-03-04 | Calculate a profile completeness percentage. |
| FR-03-05 | Horoscope details: date, time and place of birth, star, rashi, manglik status. |
| FR-03-06 | Save drafts; publish when required fields are complete. |

## 6. Business rules

| ID | Rule |
|----|------|
| BR-03-01 | A profile is only visible after phone verification. |
| BR-03-02 | Photo visibility follows Privacy & Safety settings. |
| BR-03-03 | Field lists and lookup values come from the Metadata Portal master data. |

## 7. Non-functional requirements

| ID | Requirement |
|----|-------------|
| NFR-03-01 | Images resized and compressed on upload. |
| NFR-03-02 | Profile page loads under 2 seconds on 4G. |
| NFR-03-03 | Works on mobile, tablet and laptop screens, as web and as Android / iOS apps. |
| NFR-03-04 | Tenant isolation, audit logging and subscription feature gates apply to every operation. |

## 8. Data

- MemberProfile: Id, MemberId, Sections (JSONB), Photos, CompletenessPercent, Status

## 9. Integration events

- Publishes `ProfilePublished`, `ProfileUpdated` (consumed by Search, Matching).

## 10. Acceptance criteria

_Add Given / When / Then scenarios per user story._

## 11. Open questions

- [ ] Maximum number of photos per plan?
- [ ] Which horoscope system(s) must be supported?
