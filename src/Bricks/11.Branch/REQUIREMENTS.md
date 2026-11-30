# Branch - Requirements

**Brick:** 11.Branch (Bureau Network)
**Status:** Draft, derived from the platform diagram. Review and correct before implementation.
**Owner:** _TBD_
**Last updated:** 2026-11-30

## 1. Purpose

Represent the physical branches of a bureau that members choose in the assisted path.

## 2. Actors

- Member
- Bureau Admin
- Platform Admin

## 3. Portal usage

| Portal | Usage |
|--------|-------|
| Public Portal | Find and choose a nearby branch |
| Data Entry Portal | Bureau admin manages branches |
| Metadata Portal | Approve branches |

## 4. User stories

| ID | Story |
|----|-------|
| US-11-01 | As a member, I want to find a branch near me. |
| US-11-02 | As a bureau admin, I want to add a branch with its address and opening hours. |

## 5. Functional requirements

| ID | Requirement |
|----|-------------|
| FR-11-01 | Create and edit branches: address, geo-location, contact, opening hours. |
| FR-11-02 | List branches by distance from the member. |
| FR-11-03 | Assign matchmakers to branches. |
| FR-11-04 | Deactivate a branch and move its members to another branch. |

## 6. Business rules

| ID | Rule |
|----|------|
| BR-11-01 | A branch belongs to exactly one tenant. |

## 7. Non-functional requirements

| ID | Requirement |
|----|-------------|
| NFR-11-01 | Branch finder works on mobile with location permission or a typed city. |
| NFR-11-02 | Works on mobile, tablet and laptop screens, as web and as Android / iOS apps. |
| NFR-11-03 | Tenant isolation, audit logging and subscription feature gates apply to every operation. |

## 8. Data

- BureauBranch: Id, TenantId, Name, Address, Latitude, Longitude, Status

## 9. Integration events

- Publishes `BranchDeactivated`.

## 10. Acceptance criteria

_Add Given / When / Then scenarios per user story._

## 11. Open questions

- [ ] Should members be able to book a branch visit online?
