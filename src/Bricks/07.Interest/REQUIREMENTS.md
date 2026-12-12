# Interest - Requirements

**Brick:** 07.Interest (Engagement)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `engagement`
**MVP:** Send, accept, reject, withdraw, expire with daily limits.
**Last updated:** 2026-12-12

## 1. Purpose

Represent "I am interested in this member". An accepted interest connects two members and unlocks chat and the next steps.

## 2. Actors

| Actor | Responsibility |
|----|----|
| Member | Sends and responds to interests |
| Matchmaker | Sends interests for assisted members |

## 3. Portal usage

| Portal | Usage |
|----|----|
| Public Portal | Send, accept, reject, withdraw |
| Data Entry Portal | Interests for assisted members |
| Metadata Portal | Expiry period and daily limits per plan |

## 4. User stories

| ID | Story | Priority |
|----|----|----|
| US-07-01 | As a member, I want to send an interest with a short message so that the other person knows I'm interested. | P0 |
| US-07-02 | As a member, I want to accept or reject interests so that I control who can contact me. | P0 |
| US-07-03 | As a member, I want unanswered interests to expire so that my inbox stays clean. | P2 |
| US-07-04 | As a member, I want to decline with a polite reason and as a sender get a kind message (INT-40). | P1 |
| US-07-05 | As a member, I want to be nudged to answer overdue interests before sending more (INT-42). | P1 |

## 5. Acceptance criteria

**US-07-01 Send interest**

- **Given** a member already has an active interest to the same person **when** they send another **then** it is refused as a duplicate.
- **Given** the receiver has blocked the sender **when** the sender sends an interest **then** it is refused without revealing the block.
- **Given** a Basic member reached the daily limit **when** they send another **then** they are asked to upgrade.

**INT-42 Reply nudge**

- **Given** a member has more overdue received interests than the threshold **when** they send a new interest **then** interest.reply_pending is returned.

## 6. Functional requirements

| ID | Requirement |
|----|----|
| FR-07-01 | Send with optional message. |
| FR-07-02 | Accept, reject, withdraw. |
| FR-07-03 | Expire pending interests after a configurable number of days. |
| FR-07-04 | Daily limit per plan. |
| FR-07-05 | Accepted interest creates a connection and enables chat. |

## 7. Business rules

| ID | Rule |
|----|----|
| BR-07-01 | No interest to self. |
| BR-07-02 | No duplicate active interest: UNIQUE(SenderMemberId, ReceiverMemberId, Active). |
| BR-07-03 | No interest to or from a blocked member. |
| BR-07-04 | Respect privacy rules that prohibit contact. |
| BR-07-05 | Decline reasons are a fixed list (NOT_MY_PREFERENCE, LOCATION, FAMILY_DECISION, ALREADY_IN_TALKS, OTHER); the sender only sees a generic kind message (INT-40). |
| BR-07-06 | Sending is refused with interest.reply_pending when overdue received interests reach the policy threshold; staff sources bypass and are audited (INT-42). |

## 8. Domain model

**Aggregate root:** Interest

| Entity | Table |
|----|----|
| Interest | engagement.interests |

### State machine

```
Sent -> Accepted -> Connected
Sent -> Rejected | Withdrawn | Expired
```

## 9. Domain events

| Direction | Events |
|----|----|
| Publishes | InterestSent, InterestAccepted, InterestRejected, InterestExpired |
| Consumes | MemberBlocked, MemberStatusChanged |

## 10. Non-functional requirements

| ID | Requirement |
|----|----|
| NFR-07-01 | Receiver notified within 1 minute. |
| NFR-07-02 | Availability 99.9% or better. |
| NFR-07-03 | API P95 under 500 ms for normal operations; search P95 under 1 s. |
| NFR-07-04 | Encryption in transit and at rest. |
| NFR-07-05 | Tenant isolation is mandatory: tenant context comes from the authenticated identity, never from a client-supplied tenantId. |
| NFR-07-06 | Every administrative and matchmaker action is audited (actor, tenant, action, entity, old and new value, IP, user agent, correlation id). |
| NFR-07-07 | Privacy is member-controlled and enforced on the server. |
| NFR-07-08 | DPDP Act (India) and applicable privacy obligations; soft delete is not legal erasure, so a separate anonymization workflow is required. |
| NFR-07-09 | WCAG-oriented accessibility; OWASP-oriented security. |
| NFR-07-10 | Logs, metrics and traces through OpenTelemetry. |
| NFR-07-11 | Works on phone, tablet and laptop, in browsers and as Android / iOS apps. |

## 11. Jira traceability

- SDLC epic: [SCRUM-103 EPIC-15: Communication](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-103) (Idea)
- Journey phases: [Phase 4 Engagement](../../../docs/requirements/phase-4-engagement.md)

## 12. Open questions

- [ ] Default expiry period?
- [ ] Cooling-off period before re-sending after a rejection?

## 13. Sources

- [Planning Business Model flow PHASE: 2](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278162) (local copy: `jira/confluence/1278162-planning-business-model-flow-phase-2.md`)
