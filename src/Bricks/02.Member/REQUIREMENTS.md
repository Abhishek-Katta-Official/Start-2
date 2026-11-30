# Member - Requirements

**Brick:** 02.Member (Identity & Member)
**Status:** Draft, derived from the platform diagram. Review and correct before implementation.
**Owner:** _TBD_
**Last updated:** 2026-11-30

## 1. Purpose

Keep the member account record and its lifecycle, from registration to marriage or deletion.

## 2. Actors

- Member
- Parent / Sibling (profile owner)
- Matchmaker
- Bureau Admin

## 3. Portal usage

| Portal | Usage |
|--------|-------|
| Public Portal | Manage own account, pause or delete |
| Data Entry Portal | Register members on their behalf, change status |
| Metadata Portal | Configure lifecycle statuses and reasons |

## 4. User stories

| ID | Story |
|----|-------|
| US-02-01 | As a parent, I want to create an account for my son or daughter and manage it for them. |
| US-02-02 | As a member, I want to pause my account while I am talking to someone. |
| US-02-03 | As a member, I want to mark myself as married so my profile is hidden. |
| US-02-04 | As a matchmaker, I want to register a walk-in member at the branch. |

## 5. Functional requirements

| ID | Requirement |
|----|-------------|
| FR-02-01 | Create a member linked to a user account, with "profile created by" (Self, Parent, Sibling, Relative, Friend). |
| FR-02-02 | Lifecycle statuses: Active, Paused, Married, Deleted. |
| FR-02-03 | Pause and resume an account; paused members are hidden from search. |
| FR-02-04 | Mark as married and capture an optional success story. |
| FR-02-05 | Soft-delete with a reason; permanent deletion after the retention period. |
| FR-02-06 | Link a member to a tenant and branch when registered by a bureau. |

## 6. Business rules

| ID | Rule |
|----|------|
| BR-02-01 | A deleted member cannot be found by search or matching. |
| BR-02-02 | Only the owner or bureau staff of the same tenant can change a member's status. |

## 7. Non-functional requirements

| ID | Requirement |
|----|-------------|
| NFR-02-01 | Status changes are audited. |
| NFR-02-02 | Works on mobile, tablet and laptop screens, as web and as Android / iOS apps. |
| NFR-02-03 | Tenant isolation, audit logging and subscription feature gates apply to every operation. |

## 8. Data

- MemberAccount: Id, UserAccountId, CreatedBy, TenantId, BranchId, Status, StatusReason, CreatedOn

## 9. Integration events

- Publishes `MemberStatusChanged` (consumed by Search, Matching, Notification).

## 10. Acceptance criteria

_Add Given / When / Then scenarios per user story._

## 11. Open questions

- [ ] What is the data retention period after deletion?
- [ ] Can a member belong to more than one bureau?
