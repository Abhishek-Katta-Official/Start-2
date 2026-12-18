# Chat brick: gaps

This file compares "09. Chat" in [docs/specs/09-chat.md](../specs/09-chat.md) (stories CHAT-01 to CHAT-15, acceptance criteria CHAT-001 to CHAT-018) and the brick's [REQUIREMENTS.md](../../src/Bricks/09.Chat/REQUIREMENTS.md) with the code in `src/Bricks/09.Chat`, the SharedKernel contracts and the portals.

Last reviewed: 2026-12-06. Overall coverage: about 55 % (conversations, eligibility, idempotent messages, history, read state, preferences, delegation, PrivacySafety and Interest integration, reports, outbox, permissions, tests and the Public Portal screens built; real-time delivery, attachments, notifications, retention, tenant scope and staff tools open).

## Decisions taken

| # | Decision | What the code does |
|---|----------|--------------------|
| 1 | Routes | `/api/chat/...` (no `/api/v1`). |
| 2 | Stack | .NET 10, SQL Server schema `communication` (PascalCase tables), Expo portals. |
| 3 | Error codes | `chat.<reason>` through `BusinessRuleException`: `not_found` (404, also used for non-participants so existence is not leaked), `forbidden` and `not_sender` (403), `conflict`, `invalid_transition`, `conversation_not_active` (409), `not_available`, `restricted`, `upgrade_required` (400). |
| 4 | Vendors | Real-time, push, file storage and scanning go through `Matrimony.Integrations.Abstractions` sockets; no real-time or scan socket exists yet. |
| 5 | Cross-brick data | Only SharedKernel contracts: `IInterestConnectionReader` (Interest), `IPrivacyPolicyDecider` with `chat.send` (PrivacySafety), `IEntitlementReader` `CHAT_ENABLED` on either member (Subscription), `IMemberAccessReader` with `MemberAccessArea.Communication` (Member), `ISafetyReportSubmitter` (PrivacySafety). Chat implements `IConnectionCapabilityReader` so Interest reports `chatAvailable`. |
| 6 | Status model | The spec wins over REQUIREMENTS.md v2: `Active`, `Suspended`, `UnderReview`, `Closed` (`ConversationLifecycle`). |
| 7 | Delivery | Until SignalR is added, the portal polls the thread every 4 seconds and the list every 10 seconds; `after`/`before` sequence cursors let a client catch up without duplicates. |

## What exists today

| Area | Evidence |
|------|----------|
| Domain and schema (CHAT-01) | `Conversation` (canonical member pair, `CHT-` number from a sequence, `LastSequence`, preview), `ChatMessage` (client message id, per-conversation `Sequence`, sender member and actor, delegated flag), `ConversationPreference` (read sequence, unread count, mute/archive/pin), `ConversationStatusHistory`, `ChatReportReference`, `ChatOutboxMessage`. Migration `AddConversations`. |
| Eligibility (CHAT-02, CHAT-001, CHAT-002) | `ChatEligibility`: an active Interest connection, both members' membership not stopped (`IMemberStatusReader`, CHAT-17), the PrivacySafety `chat.send` decision (fails closed) and `CHAT_ENABLED` on either member. Shortlisting alone never opens chat. |
| Conversation APIs (CHAT-03) | `POST/GET /conversations`, `GET /conversations/{id}`, `PUT /preferences`, `POST /close`; opening is idempotent per pair; a closed pair can open a new conversation. |
| Messages (CHAT-04, CHAT-003, CHAT-004, CHAT-007) | `POST /conversations/{id}/messages` rechecks participant, delegation and eligibility on every send; the same `clientMessageId` returns the original message; non-active conversations reject sends. Edit within 15 minutes and delete by the sender only. |
| History (CHAT-05, CHAT-013) | `GET /conversations/{id}/messages?before=&after=&limit=` ordered by sequence, limit capped. |
| Read state (CHAT-06, CHAT-008) | `POST /read` moves only the caller's preference forward and recomputes unread count. |
| Delegation (CHAT-14, CHAT-006) | Optional `memberUserId` query; `ChatActorResolver` requires Communication access; sender member and actor are both stored. |
| PrivacySafety (CHAT-09, CHAT-011) | `ChatPrivacySafetySubscriber`: a block suspends the pair's conversation; an unblock reactivates it only if the block suspended it. |
| Interest (CHAT-10) | `ChatInterestSubscriber`: a closed connection closes the conversation. |
| Reports (CHAT-12, CHAT-012) | `POST /reports` creates a PrivacySafety safety report (source `Message`) and keeps a `ChatReportReference`. |
| Outbox (CHAT-016) | Events are written to `ChatOutboxMessages` in the same save and dispatched to `IChatEventSubscriber`s. |
| Permissions | 15 `CHAT.*` codes in Identity (`AddChatPermissions`); `GET /statistics` is staff-only. MCP `chat_calculate_statistics`. |
| Member UI (CHAT-13) | Public Portal `/chat` (conversations with unread counts, "Start chat" for connections without one) and `/chat/[conversationId]` (thread, composer, delete own message, close, report harassment or scam, notices for suspended, under-review and closed). api-client `chatApi`, `chatKeys`. |
| Tests | `tests/Matrimony.Chat.Tests` (16). Live-checked: open, send, idempotent retry, unread and read, non-participant 404, sender-only delete, report into moderation, close blocks sending. |

## Gaps

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|--------------------|
| Real-time | Missing | SignalR hub with JWT auth, per-conversation groups, typing and reconnect sync; the portal polls today. | CHAT-07; CHAT-014 |
| Attachments | Missing | Upload through `IFileStorage`, malware-scan socket, quarantine, signed short-lived download URLs. | CHAT-08; CHAT-005, CHAT-009, CHAT-010 |
| Notifications | Built (CHAT-11) | New-message notifications (muted conversations skipped) through INotificationRequestPublisher; sequence is not in ChatEventEnvelope, so the request carries conversation id only. | CHAT-11; CHAT-015 |
| Retention | Missing | Retention policy job and member deletion clean-up (`MemberDeletionRequested`). | CHAT-017 |
| Tenant and branch scope | Missing | Conversations are platform-wide; staff views are not scoped. | CHAT-018 |
| Moderation tools | Partial | Reports reach the moderation queue; no staff transcript view (audited), no `UnderReview` transition from a case, no `ChatSuspend` action effect yet. | CHAT-12 |
| Abuse controls | Missing | Send rate limits, link and contact-detail filters, load tests. | CHAT-15 |
| Data Entry Portal | Missing | Matchmaker view for assisted members (the API already accepts `memberUserId`). | CHAT-14 |
| REQUIREMENTS.md | Outdated | Regenerate from `jira/plan/brickRequirements.json` with the spec's status model. | — |

## Cycle 2

Planned 2026-12-14 in [cycle-2.md](../process/cycles/cycle-2.md); stories in `jira/plan/backlog/15-chat.json`.

| Gap | Story | Cycle 2 scope | Status |
|-----|-------|---------------|--------|
| Real-time (CHAT-07; CHAT-014) | CHAT-07 | Pushes through the platform realtime socket (`IRealtimePublisher`, `/hubs/realtime`) from the outbox after commit; id-only hints; fetch after the last sequence on reconnect; polling only while realtime is offline. Typing and presence stay open. | Planned |
| Notifications (CHAT-11; CHAT-015) | CHAT-11 | `chat.message_received` through the Notification brick, grouped per conversation, skipped when muted, generic text | Built |
| Delivered state (market CY2-6) | CHAT-16 | `LastDeliveredSequence`, `POST /conversations/{id}/delivered`, Sent and Delivered on the sender's messages; read receipts stay private | Built |
| Suspended or closed members still reach Chat (missing-parts P0-5) | CHAT-17 | Both members Active through `IMemberStatusReader` on open and send | Built: `ChatMemberStatusGuard` reads the pair in one batched call before the privacy decision; `ChatMemberStatusRules` refuses Inactive, Suspended, ClosureRequested, DeletionRequested, Closed and Merged (the caller gets `chat.restricted`, the other member's status is never named: `chat.not_available`); a reader failure fails closed. A member without a member account (legacy) is not refused, as in Interest. |

Decision 7 above (polling) becomes the fallback only once CHAT-07 is verified. Still open after cycle 2: attachments, retention, tenant and branch scope, moderation transcript view, abuse controls, Data Entry Portal view, typing and presence, realtime for delegates, read receipts as a member setting (CY2-13).
