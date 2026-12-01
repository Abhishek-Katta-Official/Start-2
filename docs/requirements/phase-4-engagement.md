# Phase 4: Engagement

> Shortlist, send interest, accept or decline

| Stories | Story points | Implemented | Bricks |
|----|----|----|----|
| 6 | 21 | 6 of 6 | 08.Shortlist, 07.Interest, 17.PrivacySafety, 14.Subscription, 18.Notification |

## 1. Goal

Let members express and respond to interest safely, with limits by plan, so that mutual interest unlocks the next step.

## 2. Journey steps

1. Shortlist
2. Send Interest
3. Interest Accepted? (Yes -> Phase 5, No -> Rejected / Expired)

## 3. End-to-end flow

Member shortlists a profile (private) -> sends interest with a message -> receiver accepts (Connected, go to Phase 5), declines (Rejected) or ignores (Expired after N days); sender can withdraw.

## 4. Actors

| Actor | Role in this phase |
|----|----|
| Member | Shortlists and sends or answers interests |
| Matchmaker | Sends interests for assisted members |

## 5. Portals and screens

| Portal | Screens |
|----|----|
| Public Portal | Shortlist, Interests inbox and sent |
| Data Entry Portal | Interests on behalf of assisted members |

## 6. User stories

| ID | Story | Priority | Points | Portal | Epic | Jira | Status |
|----|----|----|----|----|----|----|----|
| JP4-01 | **Shortlist a profile**: As a member, I want to shortlist a profile, so that I can decide later. | P1 | 3 | Public | EPIC-15 Communication | [SCRUM-154](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-154) | Implemented |
| JP4-02 | **Send an interest**: As a member, I want to send an interest with a message, so that the other person knows I'm interested. | P0 | 5 | Public | EPIC-15 Communication | [SCRUM-155](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-155) | Implemented |
| JP4-03 | **Accept or decline an interest**: As a member, I want to accept or decline interests, so that I control who can contact me. | P0 | 5 | Public | EPIC-15 Communication | [SCRUM-156](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-156) | Implemented |
| JP4-04 | **Withdraw an interest**: As a member, I want to withdraw an interest I sent, so that I can change my mind. | P2 | 2 | Public | EPIC-15 Communication | [SCRUM-157](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-157) | Implemented |
| JP4-05 | **Expire unanswered interests**: As a member, I want unanswered interests to expire, so that my inbox stays clean. | P2 | 3 | Public | EPIC-15 Communication | [SCRUM-158](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-158) | Implemented |
| JP4-06 | **Send interests for an assisted member**: As a matchmaker, I want to send interests on behalf of my client, so that families can connect. | P1 | 3 | Data Entry | EPIC-16 CRM & Matchmaker Operations | [SCRUM-159](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-159) | Implemented |

## 7. Acceptance criteria

### JP4-01 Shortlist a profile

- **Given** I shortlist a profile **when** it is saved **then** the other member is not notified.

### JP4-02 Send an interest

- **Given** I have no active interest to this member **when** I send one **then** it is Sent and the receiver is notified.
- **Given** I reached my daily limit **when** I send another **then** I am asked to upgrade.

### JP4-03 Accept or decline an interest

- **Given** I accept an interest **when** it is saved **then** we are Connected and chat unlocks.

### JP4-04 Withdraw an interest

- **Given** my interest is Sent **when** I withdraw it **then** it becomes Withdrawn and disappears from the receiver's inbox.

### JP4-05 Expire unanswered interests

- **Given** an interest is unanswered for the expiry period **when** the daily job runs **then** it becomes Expired.

### JP4-06 Send interests for an assisted member

- **Given** my client approved a candidate **when** I send an interest **then** it is recorded as sent by the matchmaker for the client.

## 8. Functional requirements

| ID | Requirement |
|----|----|
| FR-P4-01 | Private shortlist with notes and categories. |
| FR-P4-02 | Send interest with an optional message; daily limit per plan. |
| FR-P4-03 | Accept, decline, withdraw; automatic expiry. |
| FR-P4-04 | Notifications for sent, accepted and declined interests. |

## 9. Business rules

| ID | Rule |
|----|----|
| BR-P4-01 | No interest to self, no duplicate active interest, none to or from blocked members. |
| BR-P4-02 | Shortlisting never notifies the other member. |
| BR-P4-03 | Cooling-off period before re-sending after a decline. |

## 10. API endpoints

- `GET/POST/DELETE /api/shortlists`
- `GET/POST /api/interests`
- `POST /api/interests/{id}/accept|decline|withdraw`

## 11. Domain events

`ShortlistCreated`, `InterestSent`, `InterestAccepted`, `InterestRejected`, `InterestExpired`

## 12. Out of scope for this phase

- Who shortlisted me (paid feature, later)

## 13. Open questions

- [ ] Default expiry and cooling-off periods: implemented as 30 and 30 days, editable in the Metadata Portal (Engagement); confirm with the business?
- [ ] Interest limits per plan: implemented as free (5 a day) and paid (10 a day) tiers; should each plan have its own limit?

## 14. Brick details

- [08.Shortlist](../../src/Bricks/08.Shortlist/REQUIREMENTS.md)
- [07.Interest](../../src/Bricks/07.Interest/REQUIREMENTS.md)
- [17.PrivacySafety](../../src/Bricks/17.PrivacySafety/REQUIREMENTS.md)
- [14.Subscription](../../src/Bricks/14.Subscription/REQUIREMENTS.md)
- [18.Notification](../../src/Bricks/18.Notification/REQUIREMENTS.md)
