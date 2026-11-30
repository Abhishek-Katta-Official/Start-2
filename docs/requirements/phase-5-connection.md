# Phase 5: Connection

> Chat, contact unlock and meeting

| Stories | Story points | Implemented | Bricks |
|----|----|----|----|
| 5 | 24 | 0 of 5 | 09.Chat, 17.PrivacySafety, 14.Subscription, 13.Crm, 18.Notification |

## 1. Goal

Give connected members a safe way to talk in real time and, when both are ready and the plan allows, exchange contact details and arrange a meeting.

## 2. Journey steps

1. Chat (SignalR)
2. Contact Unlock / Meeting

## 3. End-to-end flow

Interest accepted -> conversation created if chat gating passes (accepted interest + CHAT_ENABLED + privacy + no block + no moderation restriction) -> real-time messages -> contact unlock (plan feature + both consent) -> meeting scheduled (assisted path through CRM).

## 4. Actors

| Actor | Role in this phase |
|----|----|
| Member | Chats and requests contact unlock |
| Moderator | Handles reported messages |
| Matchmaker | Arranges meetings for assisted members |

## 5. Portals and screens

| Portal | Screens |
|----|----|
| Public Portal | Conversations, contact unlock |
| Data Entry Portal | Moderation, meeting scheduling |

## 6. User stories

| ID | Story | Priority | Points | Portal | Epic | Jira | Status |
|----|----|----|----|----|----|----|----|
| JP5-01 | **Chat in real time with a connection**: As a connected member, I want to chat in real time, so that we can get to know each other. | P0 | 8 | Public | EPIC-15 Communication | [SCRUM-160](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-160) | Planned |
| JP5-02 | **Mask contact details in chat**: As a member, I want phone numbers in messages hidden until contact unlock, so that my privacy is protected. | P1 | 3 | Public | EPIC-14 Profile Verification & Privacy | [SCRUM-161](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-161) | Planned |
| JP5-03 | **Unlock contact details**: As a member, I want to exchange phone numbers when we both agree, so that our families can talk. | P0 | 5 | Public | EPIC-14 Profile Verification & Privacy | [SCRUM-162](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-162) | Planned |
| JP5-04 | **Report or block from a conversation**: As a member, I want to report or block someone in chat, so that I feel safe. | P0 | 3 | Public | EPIC-14 Profile Verification & Privacy | [SCRUM-163](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-163) | Planned |
| JP5-05 | **Schedule a family meeting**: As a matchmaker, I want to schedule a meeting between two families, so that the relationship can progress. | P1 | 5 | Data Entry | EPIC-16 CRM & Matchmaker Operations | [SCRUM-164](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-164) | Planned |

## 7. Acceptance criteria

### JP5-01 Chat in real time with a connection

- **Given** our interest is accepted and my plan has chat **when** I send a message **then** it arrives within a second when the other member is online.

### JP5-02 Mask contact details in chat

- **Given** contact is not unlocked **when** a message contains a phone number **then** the number is masked.

### JP5-03 Unlock contact details

- **Given** both of us consent and my plan allows it **when** I unlock contact **then** we both see each other's phone number.

### JP5-04 Report or block from a conversation

- **Given** I block a member **when** either of us opens the conversation **then** it is closed and no new messages can be sent.

### JP5-05 Schedule a family meeting

- **Given** both families agreed **when** I schedule a meeting **then** both members are notified with date and place.

## 8. Functional requirements

| ID | Requirement |
|----|----|
| FR-P5-01 | One-to-one real-time chat with read receipts and typing indicator. |
| FR-P5-02 | Phone numbers and emails masked in messages until contact unlock. |
| FR-P5-03 | Contact unlock consumes the plan's unlock allowance. |
| FR-P5-04 | Report and block from inside a conversation. |
| FR-P5-05 | Meeting scheduling for assisted members. |

## 9. Business rules

| ID | Rule |
|----|----|
| BR-P5-01 | Chat only after an accepted interest. |
| BR-P5-02 | Blocking ends the conversation for both. |
| BR-P5-03 | Contact unlock needs consent from both members. |

## 10. API endpoints

- `SignalR hub /hubs/chat`
- `GET /api/chat/conversations`
- `POST /api/privacy-safety/contact-unlocks`
- `POST /api/crm/meetings`

## 11. Domain events

`ConversationCreated`, `MessageSent`, `ContactUnlocked`, `MeetingScheduled`

## 12. Out of scope for this phase

- Voice and video calls

## 13. Open questions

- [ ] Photo or voice messages?
- [ ] Message retention period?

## 14. Brick details

- [09.Chat](../../src/Bricks/09.Chat/REQUIREMENTS.md)
- [17.PrivacySafety](../../src/Bricks/17.PrivacySafety/REQUIREMENTS.md)
- [14.Subscription](../../src/Bricks/14.Subscription/REQUIREMENTS.md)
- [13.Crm](../../src/Bricks/13.Crm/REQUIREMENTS.md)
- [18.Notification](../../src/Bricks/18.Notification/REQUIREMENTS.md)
