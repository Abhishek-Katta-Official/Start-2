# Shortlist - Requirements

**Brick:** 08.Shortlist (Engagement)
**Status:** Draft, derived from the platform diagram. Review and correct before implementation.
**Owner:** _TBD_
**Last updated:** 2026-11-30

## 1. Purpose

Let members save profiles they like so they can decide later.

## 2. Actors

- Member
- Matchmaker

## 3. Portal usage

| Portal | Usage |
|--------|-------|
| Public Portal | Add and remove shortlisted profiles |
| Data Entry Portal | Maintain shortlists for assisted members |
| Metadata Portal | Configure shortlist size per plan |

## 4. User stories

| ID | Story |
|----|-------|
| US-08-01 | As a member, I want to shortlist a profile with one tap. |
| US-08-02 | As a member, I want to add a private note to a shortlisted profile. |
| US-08-03 | As a matchmaker, I want to shortlist profiles to discuss with the family. |

## 5. Functional requirements

| ID | Requirement |
|----|-------------|
| FR-08-01 | Add and remove profiles from a shortlist. |
| FR-08-02 | Private note per shortlisted profile. |
| FR-08-03 | Maximum shortlist size per plan. |
| FR-08-04 | Remove entries automatically when the other member is deleted or married. |

## 6. Business rules

| ID | Rule |
|----|------|
| BR-08-01 | Shortlists are private; the other member is not notified. |

## 7. Non-functional requirements

| ID | Requirement |
|----|-------------|
| NFR-08-01 | Add/remove responds instantly (optimistic UI). |
| NFR-08-02 | Works on mobile, tablet and laptop screens, as web and as Android / iOS apps. |
| NFR-08-03 | Tenant isolation, audit logging and subscription feature gates apply to every operation. |

## 8. Data

- ShortlistEntry: Id, MemberId, ShortlistedMemberId, Note, CreatedOn

## 9. Integration events

- Consumes `MemberStatusChanged`.

## 10. Acceptance criteria

_Add Given / When / Then scenarios per user story._

## 11. Open questions

- [ ] Should "who shortlisted me" be a paid feature?
