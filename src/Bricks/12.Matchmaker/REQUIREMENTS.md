# Matchmaker - Requirements

**Brick:** 12.Matchmaker (Bureau Network)
**Status:** Draft, derived from the platform diagram. Review and correct before implementation.
**Owner:** _TBD_
**Last updated:** 2026-11-30

## 1. Purpose

Manage matchmaker staff who verify profiles, search the database and curate matches for assisted members.

## 2. Actors

- Matchmaker
- Bureau Admin

## 3. Portal usage

| Portal | Usage |
|--------|-------|
| Public Portal | Members see their assigned matchmaker |
| Data Entry Portal | Matchmaker workspace |
| Metadata Portal | Configure matchmaker workload limits |

## 4. User stories

| ID | Story |
|----|-------|
| US-12-01 | As a bureau admin, I want to assign members to a matchmaker. |
| US-12-02 | As a matchmaker, I want a list of my members and their next actions. |
| US-12-03 | As a member, I want to know who my matchmaker is and how to reach them. |

## 5. Functional requirements

| ID | Requirement |
|----|-------------|
| FR-12-01 | Create matchmaker staff linked to a user account and branch. |
| FR-12-02 | Assign and reassign members. |
| FR-12-03 | Matchmaker workspace: assigned members, pending verifications, suggested matches. |
| FR-12-04 | Track matchmaker performance (feeds Reporting). |

## 6. Business rules

| ID | Rule |
|----|------|
| BR-12-01 | A matchmaker only sees members of their own tenant. |

## 7. Non-functional requirements

| ID | Requirement |
|----|-------------|
| NFR-12-01 | Workspace usable on a tablet at the branch. |
| NFR-12-02 | Works on mobile, tablet and laptop screens, as web and as Android / iOS apps. |
| NFR-12-03 | Tenant isolation, audit logging and subscription feature gates apply to every operation. |

## 8. Data

- MatchmakerStaff: Id, UserAccountId, TenantId, BranchId, MaxAssignedMembers, Status

## 9. Integration events

- Publishes `MemberAssigned`.

## 10. Acceptance criteria

_Add Given / When / Then scenarios per user story._

## 11. Open questions

- [ ] Maximum members per matchmaker?
