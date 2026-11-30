# Chat - Requirements

**Brick:** 09.Chat (Engagement)
**Status:** Draft, derived from the platform diagram. Review and correct before implementation.
**Owner:** _TBD_
**Last updated:** 2026-11-30

## 1. Purpose

Real-time messaging between members with an accepted interest.

## 2. Actors

- Member
- Moderator

## 3. Portal usage

| Portal | Usage |
|--------|-------|
| Public Portal | Chat with accepted matches |
| Data Entry Portal | Moderators review reported conversations |
| Metadata Portal | Configure chat availability per plan and moderation rules |

## 4. User stories

| ID | Story |
|----|-------|
| US-09-01 | As a member, I want to chat in real time with someone who accepted my interest. |
| US-09-02 | As a member, I want to see when my message was delivered and read. |
| US-09-03 | As a member, I want to report an abusive message. |

## 5. Functional requirements

| ID | Requirement |
|----|-------------|
| FR-09-01 | One-to-one chat over SignalR with message history. |
| FR-09-02 | Delivery and read receipts; typing indicator. |
| FR-09-03 | Report a message (goes to Privacy & Safety). |
| FR-09-04 | Filter or mask phone numbers and emails until contact unlock. |
| FR-09-05 | Push notifications for new messages when the app is closed. |

## 6. Business rules

| ID | Rule |
|----|------|
| BR-09-01 | Chat is only available after an interest is accepted. |
| BR-09-02 | Blocking a member ends the conversation for both. |
| BR-09-03 | Chat availability follows Subscription feature gates. |

## 7. Non-functional requirements

| ID | Requirement |
|----|-------------|
| NFR-09-01 | Message delivery under 1 second when both are online. |
| NFR-09-02 | Messages encrypted in transit; retained for a configurable period. |
| NFR-09-03 | Works on mobile, tablet and laptop screens, as web and as Android / iOS apps. |
| NFR-09-04 | Tenant isolation, audit logging and subscription feature gates apply to every operation. |

## 8. Data

- ChatMessage: Id, ConversationId, SenderMemberId, Body, SentOn, DeliveredOn, ReadOn

## 9. Integration events

- Consumes `InterestAccepted`, `MemberBlocked`.
- Publishes `MessageSent` (consumed by Notification).

## 10. Acceptance criteria

_Add Given / When / Then scenarios per user story._

## 11. Open questions

- [ ] Are photo or voice messages needed?
- [ ] Message retention period?
