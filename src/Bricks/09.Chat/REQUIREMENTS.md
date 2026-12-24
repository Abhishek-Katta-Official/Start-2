# Chat - Requirements

**Brick:** 09.Chat (Engagement)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `communication`
**MVP:** One-to-one text chat with read receipts. Attachments and presence in V1.
**Last updated:** 2026-12-24

## 1. Purpose

Real-time conversations between connected members. Chat is a separate technical subsystem (SignalR) because real-time traffic scales differently from REST.

## 2. Actors

| Actor | Responsibility |
|----|----|
| Member | Chats with connections |
| Moderator | Reviews reported conversations |

## 3. Portal usage

| Portal | Usage |
|----|----|
| Public Portal | Conversations |
| Data Entry Portal | Moderation of reported messages |
| Metadata Portal | Chat availability per plan, moderation rules |

## 4. User stories

| ID | Story | Priority |
|----|----|----|
| US-09-01 | As a member, I want to chat in real time with someone who accepted my interest. | P0 |
| US-09-02 | As a member, I want read and typing indicators so that I know the other person is engaged. | P2 |
| US-09-03 | As a member, I want to report a message so that abuse is handled. | P1 |

## 5. Acceptance criteria

**US-09-01 Chat gating**

- **Given** the interest is accepted, the plan has CHAT_ENABLED, privacy allows it, there is no block and no moderation restriction **when** a member opens chat **then** the conversation is created.
- **Given** any of those conditions fails **when** a member opens chat **then** chat is refused with the reason (for example upgrade required).

## 6. Functional requirements

| ID | Requirement |
|----|----|
| FR-09-01 | Conversations, participants, messages, attachments, read receipts, typing status, presence. |
| FR-09-02 | Mask phone numbers and emails in messages until contact unlock. |
| FR-09-03 | Push notification when offline. |
| FR-09-04 | Report message; block ends the conversation. |
| FR-09-05 | Cycle 2 (CHAT-07): new messages, conversation changes and delivered state are pushed through the realtime socket (IRealtimePublisher) after commit as id-only hints; clients fetch after their last sequence and poll only while realtime is offline. |
| FR-09-06 | Cycle 2 (CHAT-16): Sent and Delivered state on the sender's messages (LastDeliveredSequence); read state stays private. |
| FR-09-07 | Cycle 2 (CHAT-11): chat.message_received notifications through the Notification brick, grouped per conversation, skipped for muted conversations. |

## 7. Business rules

| ID | Rule |
|----|----|
| BR-09-01 | UNIQUE(ConversationId, MemberId) for participants. |
| BR-09-02 | Chat requires: accepted interest + subscription permission + privacy permission + no block + no moderation restriction. |
| BR-09-03 | Both members must be Active (IMemberStatusReader) to open or send (CHAT-17). |
| BR-09-04 | Realtime payloads carry ids and sequences only, never message text or names (CHAT-07). |

## 8. Domain model

**Aggregate root:** Conversation

| Entity | Table |
|----|----|
| Conversation | communication.conversations |
| ConversationParticipant | communication.conversation_participants |
| Message | communication.messages |
| MessageAttachment | communication.message_attachments |
| MessageReadReceipt | communication.message_reads |
| UserPresence | communication.user_presence |

### State machine

```
Active -> Suspended | UnderReview -> Active; any -> Closed (spec model, ConversationLifecycle)
```

## 9. Domain events

| Direction | Events |
|----|----|
| Publishes | ConversationOpened, MessageSent, MessagesDelivered, ConversationSuspended, ConversationReactivated, ConversationClosed |
| Consumes | InterestAccepted, MemberBlocked, SubscriptionExpired |

## 10. Non-functional requirements

| ID | Requirement |
|----|----|
| NFR-09-01 | Delivery under 1 s when both are online. |
| NFR-09-02 | Message retention period configurable. |
| NFR-09-03 | Availability 99.9% or better. |
| NFR-09-04 | API P95 under 500 ms for normal operations; search P95 under 1 s. |
| NFR-09-05 | Encryption in transit and at rest. |
| NFR-09-06 | Tenant isolation is mandatory: tenant context comes from the authenticated identity, never from a client-supplied tenantId. |
| NFR-09-07 | Every administrative and matchmaker action is audited (actor, tenant, action, entity, old and new value, IP, user agent, correlation id). |
| NFR-09-08 | Privacy is member-controlled and enforced on the server. |
| NFR-09-09 | DPDP Act (India) and applicable privacy obligations; soft delete is not legal erasure, so a separate anonymization workflow is required. |
| NFR-09-10 | WCAG-oriented accessibility; OWASP-oriented security. |
| NFR-09-11 | Logs, metrics and traces through OpenTelemetry. |
| NFR-09-12 | Works on phone, tablet and laptop, in browsers and as Android / iOS apps. |

## 11. Jira traceability

- SDLC epic: [SCRUM-103 EPIC-15: Communication](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-103) (Idea)
- Journey phases: [Phase 5 Connection](../../../docs/requirements/phase-5-connection.md)

## 12. Open questions

- [ ] Photo or voice messages?
- [ ] Message retention period?

## 13. Sources

- [Planning Business Model flow PHASE: 1](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278137) (local copy: `jira/confluence/1278137-planning-business-model-flow-phase-1.md`)
- [Planning Business Model flow PHASE: 2](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278162) (local copy: `jira/confluence/1278162-planning-business-model-flow-phase-2.md`)
