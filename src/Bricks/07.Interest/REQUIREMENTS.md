# Interest - Requirements

**Brick:** 07.Interest (Engagement)
**Status:** Draft, derived from the platform diagram. Review and correct before implementation.
**Owner:** _TBD_
**Last updated:** 2026-11-30

## 1. Purpose

Let members express interest in each other. An accepted interest unlocks chat and the next steps.

## 2. Actors

- Member
- Matchmaker (on behalf of assisted members)

## 3. Portal usage

| Portal | Usage |
|--------|-------|
| Public Portal | Send, accept, decline interests |
| Data Entry Portal | Send interests for assisted members, track responses |
| Metadata Portal | Configure expiry period and daily limits per plan |

## 4. User stories

| ID | Story |
|----|-------|
| US-07-01 | As a member, I want to send an interest with a short message. |
| US-07-02 | As a member, I want to accept or decline interests I receive. |
| US-07-03 | As a member, I want unanswered interests to expire so my inbox stays clean. |

## 5. Functional requirements

| ID | Requirement |
|----|-------------|
| FR-07-01 | Send an interest with an optional message. |
| FR-07-02 | States: Pending, Accepted, Declined, Expired, Withdrawn. |
| FR-07-03 | Expire pending interests after a configurable number of days (scheduled job). |
| FR-07-04 | Daily sending limit per plan. |
| FR-07-05 | Accepting an interest enables Chat between the two members. |

## 6. Business rules

| ID | Rule |
|----|------|
| BR-07-01 | Only one active interest between the same two members. |
| BR-07-02 | Blocked members cannot send interests to each other. |
| BR-07-03 | Declined interests cannot be re-sent for a cooling-off period. |

## 7. Non-functional requirements

| ID | Requirement |
|----|-------------|
| NFR-07-01 | Recipient is notified within one minute. |
| NFR-07-02 | Works on mobile, tablet and laptop screens, as web and as Android / iOS apps. |
| NFR-07-03 | Tenant isolation, audit logging and subscription feature gates apply to every operation. |

## 8. Data

- InterestRequest: Id, SenderMemberId, ReceiverMemberId, Message, Status, SentOn, RespondedOn, ExpiresOn

## 9. Integration events

- Publishes `InterestSent`, `InterestAccepted`, `InterestDeclined`, `InterestExpired`.

## 10. Acceptance criteria

_Add Given / When / Then scenarios per user story._

## 11. Open questions

- [ ] Default expiry period?
- [ ] Cooling-off period after a decline?
