# Chat brick: gaps

This file compares "09. Chat" in [docs/specs/09-chat.md](../specs/09-chat.md) (stories CHAT-01 to CHAT-15, acceptance criteria CHAT-001 to CHAT-018) and the brick's [REQUIREMENTS.md](../../src/Bricks/09.Chat/REQUIREMENTS.md) with the code in `src/Bricks/09.Chat`, the SharedKernel contracts and the portals.

Last reviewed: 2026-12-05.

Overall: the brick is still the generated template. It has the seven projects, the `communication` schema and one placeholder table. No conversation, message, receipt, attachment or eligibility logic exists. Estimated coverage: about 3 percent, which is the scaffolding only.

## Decisions taken

| # | Decision | What the code does or will do |
|---|----------|-------------------------------|
| 1 | Routes | The spec uses `/api/v1/chat`. The project has no versioned routes, so the endpoints will live under `/api/chat/...` (`/api/chat/conversations`, `/api/chat/messages/{id}`, `/api/chat/attachments/{id}`). The placeholder `/api/chat`, `/api/chat/{id}` and `/api/chat/statistics` routes are replaced. |
| 2 | Stack | The project uses .NET 10, SQL Server (schema `communication`, PascalCase tables such as `Conversations`, not the snake_case names in REQUIREMENTS.md section 8) and Expo portals. It does not use .NET 8, PostgreSQL or React web. |
| 3 | Error codes | Codes use the project's `chat.<reason>` form through `BusinessRuleException` (`chat.not_eligible`, `chat.conversation_closed`, `chat.forbidden`, `chat.blocked`, `chat.upgrade_required`), not upper-case spec names. |
| 4 | Vendors | Real-time delivery, push, file storage, malware scanning and cache go through `Matrimony.Integrations.Abstractions` sockets. The brick never calls a vendor directly. A real-time socket and a scan socket do not exist yet (see gaps). |
| 5 | Cross-brick data | Chat reads other bricks only through SharedKernel contracts, with the user id as the shared key. It uses `IInterestConnectionReader` (Interest), `IMemberBlockReader` (PrivacySafety), `IFeatureGate` with `CHAT_ENABLED` (Subscription), `IMemberAccessReader` with `MemberAccessArea.Communication` (Member), `IMemberStatusReader` and `IMemberPlacementReader` (Member). |
| 6 | Conflicting sources | REQUIREMENTS.md (Draft v2) and the spec disagree in four places. The spec wins in each case, and REQUIREMENTS.md must be regenerated from `jira/plan/brickRequirements.json`: (a) state machine `Created -> Active -> Paused -> Blocked -> Closed` versus spec statuses `ACTIVE, ARCHIVED, CLOSED, SUSPENDED, UNDER_REVIEW`; (b) "archive" is a per-user preference in the spec, not a conversation status; (c) "block ends the conversation" versus the spec's configured treatment (suspend, close or restrict); (d) entity names `MessageReadReceipt`, `UserPresence`, `MessageAttachment` versus `MessageReceipt`, `ChatAttachment`, `ConversationPreference`. |
| 7 | Interest messages | `InterestMessage` in the Interest brick is the pre-connection note and information request attached to an interest. It is not chat and stays in Interest. Chat starts only after the connection is active. |

## What exists today

| Area | Evidence | Status |
|------|----------|--------|
| Project skeleton, solution entries, host registration | `src/Bricks/09.Chat/Matrimony.Chat.*` (7 projects), `Matrimony.sln`, `src/Host/Matrimony.Api/Composition/BrickServiceRegistration.cs` (`AddChatApi`), `BrickEndpointMapping.cs` (`MapChatEndpoints`), MCP `BrickToolRegistration` | Done (template) |
| DbContext and schema | `Matrimony.Chat.Infrastructure/Persistence/ChatDbContext.cs` (schema `communication`), design-time factory | Done (template) |
| Placeholder entity | `Matrimony.Chat.Domain/Entities/ChatMessage.cs`: status only (`Pending`, `Active`, `Archived`), no conversation, sender or text. Migration `20261130185555_InitialCreate` creates `communication.ChatMessages`. | Must be replaced |
| Placeholder service, endpoints, MCP tools | `ChatMessageService` (list, find, create, statistics), `Api/Endpoints/ChatEndpoints.cs`, `Mcp/Tools/ChatTools.cs` (`chat_list`, `chat_find`, `chat_create`, `chat_calculate_statistics`) | Must be replaced |
| Feature code | `SharedKernel/FeatureCodes.cs` `CHAT_ENABLED`. It is seeded on PREMIUM, ELITE, LUXURY and ULTRA_LUXURY in `Subscription.Infrastructure/Persistence/Seeds/SubscriptionPlanSeed.cs` and read through `IFeatureGate` (`SubscriptionFeatureGate`). | Done (contract ready) |
| Connection contract | `SharedKernel/Interests/IInterestConnectionReader.cs`, implemented by `Interest.Infrastructure/Repositories/InterestConnectionReader.cs` (active `InterestConnection` only). Interest events (`InterestConnectionClosed`, `InterestBlocked`) go to `IInterestEventSubscriber`. | Done (contract ready) |
| Chat capability shown by Interest | `SharedKernel/Interests/IConnectionCapabilityReader.cs`. The only implementation is `Interest.BusinessLogicServices/Helpers/ClosedConnectionCapabilityReader.cs`, which always answers "chat unavailable". The UI text in `packages/ui/src/formatting/describeInterest.ts` says chat "opens in the next release". | Partial (stub) |
| Block contract | `SharedKernel/Safety/IMemberBlockReader.cs`, implemented by `PrivacySafety.BusinessLogicServices/Services/MemberBlockReader.cs` (lists blocks in both directions) | Done (blocks only) |
| Delegation contract | `SharedKernel/Members/IMemberAccessReader.cs` with `MemberAccessArea.Communication`, implemented by Member (`AccessScopeRules`). Interest already uses it. | Done (contract ready) |
| Storage socket | `Integrations.Abstractions/Storage/IFileStorage.cs` (upload, `CreateReadUrlAsync` with lifetime, open, delete) | Partial (no upload session, checksum or scan) |
| Notification socket | `Integrations.Abstractions/Notifications/INotificationDispatcher.cs` | Done (socket ready) |
| Public Portal chat screen | `apps/public-portal/src/app/chat.tsx` only shows a `BrickStatisticsCard` against `/api/chat/statistics`. It is not in `navigationItems.ts`. | Must be replaced |
| api-client | `packages/api-client/src/types/BrickRoute.ts` has `'chat'`. `InterestNextActions.chatAvailable` exists. There is no `chatApi` and no chat types or query keys. | Missing |
| Unit tests | There is no `tests/Matrimony.Chat.Tests` project. | Missing |

## Coverage by spec section

| Spec section | Status | Notes |
|--------------|--------|-------|
| 9.1 Purpose and boundary | Partial | Boundary contracts exist in other bricks (connection, block, feature gate, delegation). Chat uses none of them. |
| 9.2 A Conversation creation | Missing | There is no `Conversation`, no idempotent create or retrieve, no pair canonicalisation and no eligibility check. |
| 9.2 B Messaging | Missing | There is no text, `ClientMessageId`, length validation, edit or delete rules, or system events. |
| 9.2 C Receipts | Missing | There is no `MessageReceipt` and no read pointer. |
| 9.2 D Attachments | Missing | There are no upload sessions, signed URLs or scan. The storage socket exists. |
| 9.2 E Safety | Missing | There is no recheck on send, no block treatment and no reports. |
| 9.2 F Conversation preferences | Missing | There is no mute, archive or pin. |
| 9.3 Entities (8) | Missing | None of `Conversation`, `ConversationParticipant`, `Message`, `MessageReceipt`, `ChatAttachment`, `ConversationPreference`, `ConversationStatusHistory`, `ChatReportReference` exists. |
| 9.4 Lifecycle and rules | Missing | There is no state machine, no unique keys, no outbox and no retention. |
| 9.5 API (17 routes + SignalR) | Missing | Only the four placeholder routes exist, and they have no authorization. There is no SignalR anywhere in the solution. |
| 9.6 Frontend | Missing | There is no list, timeline, composer, receipts, retry or reconnect UI. |
| 9.7 Permissions (15 `CHAT.*`) | Missing | There are no `CHAT.*` entries in the Identity catalogue. |
| 9.9 NFR and monitoring | Missing | |

## Acceptance criteria

| ID | Criterion | Status |
|----|-----------|--------|
| CHAT-001 | Shortlist alone never grants chat access | Missing. The rule is trivially true today only because nothing grants access. |
| CHAT-002 | Only eligible members create or retrieve a conversation | Missing |
| CHAT-003 | Every send rechecks participant, delegation and safety | Missing |
| CHAT-004 | Client retry does not duplicate a message | Missing |
| CHAT-005 | A nonparticipant cannot read history or download an attachment | Missing. Today the placeholder `GET /api/chat` is anonymous. |
| CHAT-006 | The delegated actor and the represented member are recorded | Missing |
| CHAT-007 | A closed or suspended conversation rejects messages | Missing |
| CHAT-008 | A read receipt updates only the correct participant | Missing |
| CHAT-009 | An attachment can't be downloaded before the scan passes | Missing (no scan socket) |
| CHAT-010 | An expired signed URL is unusable | Missing. `IFileStorage.CreateReadUrlAsync` takes a lifetime, but the local adapter's expiry behaviour is not verified. |
| CHAT-011 | A block prevents subsequent communication | Missing (contract ready) |
| CHAT-012 | A report creates a restricted PrivacySafety case | Missing. PrivacySafety `AbuseReport` is still a template entity, and no report contract exists. |
| CHAT-013 | Pagination is stable and bounded | Missing |
| CHAT-014 | Reconnect synchronises missed messages without duplication | Missing |
| CHAT-015 | A notification outage does not lose a message | Missing |
| CHAT-016 | The message and its outbox event commit atomically | Missing |
| CHAT-017 | Message deletion follows the retention policy | Missing. The retention period is an open question in REQUIREMENTS.md. |
| CHAT-018 | Tenant and branch scope is enforced | Missing. It also waits for tenant resolution (JP7-06). |

## Gaps

### P0: chat cannot work without these

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|--------------------|
| Domain and schema | Missing | Replace `ChatMessage` with the spec model: `Conversation` (with a `CHT-` number sequence, type, status, source, tenant and branch, `LastMessageAtUtc`), `ConversationParticipant` (unique on conversation and user), `Message` (unique on `(ConversationId, SenderUserId, ClientMessageId)`, sender and represented member, type, status, moderation status), `MessageReceipt` (unique on `(MessageId, ParticipantId)`), `ConversationStatusHistory`, `ChatOutboxMessage`. Conversations implement `ITenantScoped`. Add a filtered unique index on the canonical member pair (lower user id, higher user id) for open conversations. | CHAT-01, CHAT-016 |
| Remove the placeholder | Must replace | Drop `communication.ChatMessages` in a new migration. The rows hold only a status, so no data is lost. Remove `IChatMessageService`, `ChatMessageMapper`, `ChatMessageStatistics`, the placeholder endpoints and the four MCP tools, and replace the `chat.tsx` statistics card. | CHAT-01 |
| Authorization on every route | Missing | The placeholder endpoints have no `RequireAuthorization`, and the host has no fallback policy, so `POST /api/chat` and `GET /api/chat` are anonymous. Every new route needs `SignedIn` plus a participant or delegate check in the service. Add `CHAT.*` permissions (spec 9.7) to the Identity catalogue through a contract or a request to the Identity brick. | CHAT-005, CHAT-018 |
| Eligibility guard | Missing | `ChatEligibilityGuard` in `Domain/Rules` plus helper. It checks an active connection (`IInterestConnectionReader`), `CHAT_ENABLED` (`IFeatureGate`), no block in either direction (`IMemberBlockReader`), both members active (`IMemberStatusReader`), and the actor is the member or a delegate with `Communication` access (`IMemberAccessReader`). It never reads a shortlist, search or score. Each failure gives a reason code such as `chat.upgrade_required`. | CHAT-02, CHAT-001, CHAT-002 |
| Conversation APIs | Missing | Create or retrieve idempotently, list (with unread counts and preference flags), and get one. The routes are `/api/chat/conversations` and `/api/chat/conversations/{id}`. | CHAT-03 |
| Message send and idempotency | Missing | `POST /api/chat/conversations/{id}/messages` with `clientMessageId`. It rechecks the conversation state, participant, delegation, block and plan on every send. A retry with the same key returns the stored message, enforced by the unique index. The message and its outbox event are saved in one save, and the message is persisted before any delivery. | CHAT-04, CHAT-003, CHAT-004, CHAT-007, CHAT-016 |
| History and pagination | Missing | A cursor on `(SentAtUtc, Id)` with a maximum page size. Deleted messages are shown as tombstones. | CHAT-05, CHAT-013 |
| Read receipts | Missing | `POST /conversations/{id}/read` moves only the caller's participant read pointer and receipts. It is idempotent and never moves backwards. Unread counts come from the pointer. | CHAT-06, CHAT-008 |
| Interest integration | Partial | Register a Chat implementation of `IConnectionCapabilityReader` so Interest shows `chatAvailable`. Interest registers its stub with `TryAddScoped` before `AddChatApi`, so Chat must replace that registration. Subscribe to `IInterestEventSubscriber` for `InterestConnectionClosed`, `InterestBlocked` and `InterestUnderReview` to close, suspend or restore conversations idempotently. | CHAT-10 |
| Block enforcement | Missing | Check blocks before each send. There is no `MemberBlocked` event contract from PrivacySafety yet, so existing conversations can only be suspended lazily on the next access until PrivacySafety publishes the event. A matchmaker or tenant admin can never override a block. | CHAT-09, CHAT-011 |
| Member UI | Missing | Public Portal: a conversation list with unread counts (`/chat`), a timeline and composer (`/chat/[conversationId]`), pending, sent, read and failed states, retry with the same `clientMessageId`, and an "Open chat" button on connected interests. api-client: `chatApi`, `chatKeys`, types. Add a navigation item. Render text as plain `Text` only and never cache bodies outside React Query memory. | CHAT-13 |
| Unit tests | Missing | Create `tests/Matrimony.Chat.Tests` covering eligibility, pair canonicalisation, the status machine, idempotency, the receipt pointer and the edit window. | CHAT-15 |

### P1: required for a safe release

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|--------------------|
| Real-time delivery | Missing | There is no SignalR hub, and no socket for real-time delivery. Add an `IRealtimePublisher`-style socket in `Integrations.Abstractions` with an in-process development adapter, an authenticated hub (`/hubs/chat`) with per-conversation group authorization, and at-least-once delivery from the outbox. REST remains the recovery source (`?after=` cursor). | CHAT-07, CHAT-014 |
| Delegated sending | Missing | Record `SenderUserId` (actor), `SenderMemberId` and `RepresentedMemberId`. Show "sent by family" in the timeline. Whether matchmakers may join is an open platform decision (baseline G.3); the default is no. | CHAT-14, CHAT-006 |
| Notification integration | Missing | Send an offline push or in-app notice (`chat.new_message`, with no body in the payload) through `INotificationDispatcher` from the outbox consumer. A dispatch failure never rolls back the message. | CHAT-11, CHAT-015 |
| Reports | Missing | `POST /conversations/{id}/reports` and `/messages/{id}/reports` store a `ChatReportReference`. This needs a SharedKernel report contract implemented by PrivacySafety, whose `AbuseReport` is still a template. The reporter's identity is never shown to the reported member. | CHAT-12, CHAT-012 |
| Safety restrictions | Missing | There is no SharedKernel contract for PrivacySafety restrictions or moderation holds (only blocks), and no `UNDER_REVIEW` or `SUSPENDED` handling. | CHAT-09 |
| Close conversation | Missing | `POST /conversations/{id}/close` records status history with a reason code. Closing is separate from archiving. | CHAT-03, CHAT-007 |
| Conversation preferences | Missing | `ConversationPreference`: mute (optionally until a time), archive and unarchive, pin, per user only. | CHAT-03 |
| Edit and delete | Missing | `PUT` and `DELETE /api/chat/messages/{id}`: sender only, time-bound edit window, audited, a tombstone instead of a silent rewrite. | CHAT-04, CHAT-017 |
| Contact masking | Missing | REQUIREMENTS FR-09-02 and JP5-02 ask for phone numbers and emails in messages to be masked until contact unlock (`CONTACT_UNLOCK`). There is no unlock contract yet. | JP5-02 |
| Tenant and branch scope | Partial | Stamp the tenant and branch from `IMemberPlacementReader` when a conversation is created. Staff moderation views need `IStaffScopeReader`. Full isolation waits for tenant resolution (JP7-06). | CHAT-018 |
| MCP tools | Must replace | Replace the placeholder tools with read-only metadata tools (`chat_find_conversation`, `chat_list_conversations` for one member). The MCP host has no authentication, so tools must never return message bodies. | CHAT-03 |

### P2: later phase

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|--------------------|
| Attachments | Missing | Upload session, complete, scan and signed download (`ChatAttachment`). This needs `IFileStorage` upload-session and checksum support plus a malware-scan socket, EXIF stripping, quotas and expiry. Downloads recheck the participant and scan status. | CHAT-08, CHAT-009, CHAT-010, CHAT-005 |
| Typing and presence | Missing | Ephemeral state through `ICacheStore`, only where privacy preferences allow. Read, online and last-seen are hidden when prohibited. | US-09-02 |
| Moderation console | Missing | Data Entry Portal view of reported conversations (`CHAT.MODERATION.VIEW/MANAGE`). Metadata Portal settings for message length, edit window, retention and chat by plan (`CHAT.CONFIG.MANAGE`). | CHAT-12 |
| Retention and legal hold | Missing | Retention period (an open question), anonymisation on `MemberDeletionRequested`, legal and safety hold. | CHAT-017 |
| Audit view | Missing | `CHAT.AUDIT.VIEW` over status history and moderation actions. | CHAT-15 |
| Observability, abuse and load | Missing | Rate limits per sender, metrics (queue lag, delivery failures, reconnects, scan failures, reports), a P95 under 500 ms load test, and IDOR and replay tests. | CHAT-15 |

## Dependencies on other bricks

| Brick | Needed contract | State |
|-------|-----------------|-------|
| 07 Interest | `IInterestConnectionReader`, `IInterestEventSubscriber` (connection closed, blocked, under review); Chat implements `IConnectionCapabilityReader` | Ready |
| 14 Subscription | `IFeatureGate` + `CHAT_ENABLED` (and `CONTACT_UNLOCK` for masking) | Ready |
| 17 PrivacySafety | `IMemberBlockReader` (ready); block and unblock events, a restriction reader, a report-case contract, privacy preferences for read receipts and presence | Partial: blocks only, `AbuseReport` is a template |
| 02 Member | `IMemberAccessReader` (`Communication`), `IMemberStatusReader`, `IMemberPlacementReader`, `MemberDeletionRequested` | Ready |
| 01 Identity | `CHAT.*` permissions in the catalogue | Missing |
| 18 Notification | `INotificationDispatcher` socket (ready); a template code for `chat.new_message` | Partial |
| Integrations | A real-time socket, a malware-scan socket, `IFileStorage` upload sessions and checksums | Missing |

## Suggested implementation order

1. CHAT-01: new entities, configurations, `ChatOutboxMessage`, and a migration that drops `ChatMessages`. Add domain rules and the unit-test project.
2. CHAT-02, CHAT-10, CHAT-09 (blocks): eligibility guard over the ready contracts; Chat's `IConnectionCapabilityReader`; Interest event subscriber.
3. CHAT-03, CHAT-04, CHAT-05, CHAT-06: conversation, message, history and read endpoints with authorization on every route. Replace the placeholder endpoints and MCP tools.
4. CHAT-13: api-client `chatApi` and the Public Portal list and timeline with polling, plus "Open chat" from Interests.
5. CHAT-14, CHAT-11: delegated sending, and outbox-driven notifications.
6. CHAT-07: real-time socket, hub and reconnect sync.
7. CHAT-12 and safety restrictions, after PrivacySafety provides the report and restriction contracts. Then close, mute, archive and edit or delete.
8. CHAT-08, presence, moderation and configuration screens, retention, then CHAT-15 audit, abuse and load tests.
