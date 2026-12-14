# 09. CHAT

Source: "Start Project System Requirements Baseline — Modules 09 to 20", version 1.0, 05 December 2026. Read [00-platform-baseline.md](00-platform-baseline.md) first for the common rules and the project adaptations.

```text
9.1 PURPOSE AND BOUNDARY

Chat manages authorized conversations and messages between members. It
owns conversation participants, message lifecycle, read/delivery
receipts, attachment metadata, conversation preferences, chat moderation
references and real-time delivery.

It does not own: - Authentication (Identity). - Member lifecycle
(Member). - Formal interest requests (Interest). - Candidate collections
(Shortlist). - Global blocks/consent/safety decisions (PrivacySafety). -
General email/SMS/push delivery (Notification). - Candidate biodata
(Profile).

Recommended default eligibility: a member-to-member conversation is
available after an accepted Interest Request establishes an active
InterestConnection, and PrivacySafety allows communication. Acceptance
must not automatically reveal phone, email, address or unrestricted
contact details. Chat access is checked independently and can later be
suspended.

9.2 FUNCTIONAL REQUIREMENTS

A. Conversation creation - Create or retrieve a conversation
idempotently for an eligible member pair. - Validate both members,
member status, represented-user authority, active InterestConnection,
privacy policy, block status, subscription rules and tenant
restrictions. - Standard member-to-member conversation has exactly two
member participants. - Canonicalize the member pair to prevent duplicate
active conversations. - Record source reference, creator, tenant/branch
context and timestamps. - Do not create chat from a shortlist, search
result or match score alone.

B. Messaging - Support text messages in MVP. - Support approved
image/document attachments in a later phase. - Validate message length,
type, content and participant status server-side. - Client creates a
stable ClientMessageId; retries must not create duplicate messages. -
Persist before attempting real-time delivery. - Preserve sender identity
and represented member when delegated sending is permitted. -
Edit/delete rules must be explicit, time-bound where appropriate and
audited. - Do not silently rewrite message history. - System events must
be distinguishable from user-authored messages.

C. Receipts - Track accepted, delivered, read and failed states
separately. - A read receipt updates only the receiving participant. -
Do not expose read/online/last-seen information when privacy preferences
prohibit it. - Read operations are idempotent.

D. Attachments - Use pre-authorized upload sessions. - Validate file
extension, actual media type, size and checksum. - Malware scan before
recipient access. - Private storage only; never expose permanent object
URLs. - Short-lived signed download URLs after authorization. - Reject
executable and prohibited file formats. - Strip GPS/EXIF from public
derivatives where appropriate. - Apply quotas, expiry and retention
policy.

E. Safety - Recheck PrivacySafety before each send and attachment
download. - Blocks/restrictions prevent new messages immediately after
becoming effective. - Apply configured treatment to existing
conversations: suspend, close or restrict. - Allow member reporting of a
conversation/message. - Do not reveal the reporter identity or private
moderation rationale to the reported member. - Moderation cases are
owned by PrivacySafety; Chat keeps references and relevant message IDs.

F. Conversation preferences - Mute, unmute, archive, unarchive and pin
per user. - These are user-specific preferences and must not change the
other participant’s conversation state. - Closing a conversation is a
separate lifecycle action from archiving it.

9.3 ENTITIES

Conversation: Id, ConversationNumber, Type (MEMBER_TO_MEMBER, SUPPORT,
MEMBER_TO_MATCHMAKER only if explicitly allowed), Status (ACTIVE,
ARCHIVED, CLOSED, SUSPENDED, UNDER_REVIEW), SourceType,
SourceReferenceId, TenantId, BranchId, CreatedAtUtc, LastMessageAtUtc,
ClosedAtUtc, RowVersion.

ConversationParticipant: Id, ConversationId, UserId, MemberId nullable,
RepresentedMemberId nullable, Role, Status, JoinedAtUtc, LeftAtUtc,
LastReadMessageId, LastReadAtUtc.

Message: Id, ConversationId, SenderUserId, SenderMemberId, SenderRole,
ClientMessageId, Type (TEXT, IMAGE, DOCUMENT, SYSTEM_EVENT),
TextContent, AttachmentId, ReplyToMessageId, Status, SentAtUtc,
EditedAtUtc, DeletedAtUtc, ModerationStatus. Unique key:
(ConversationId, SenderUserId, ClientMessageId).

MessageReceipt: Id, MessageId, ParticipantId, Status (QUEUED, DELIVERED,
READ, FAILED), DeliveredAtUtc, ReadAtUtc, FailureCode. Unique key:
(MessageId, ParticipantId).

ChatAttachment: Id, ConversationId, UploadedByUserId, StorageObjectKey,
SanitizedFileName, MediaType, SizeBytes, Checksum, ScanStatus,
CreatedAtUtc, ExpiresAtUtc.

ConversationPreference: ConversationId, UserId, IsMuted, MutedUntilUtc,
IsArchived, IsPinned, LastReadMessageId, LastReadAtUtc.

ConversationStatusHistory: Id, ConversationId, OldStatus, NewStatus,
ActorUserId, ReasonCode, CreatedAtUtc, CorrelationId.

ChatReportReference: Id, ConversationId, MessageId nullable,
PrivacySafetyCaseId, CreatedByUserId, CreatedAtUtc.

9.4 LIFECYCLE AND RULES - Only active participants or specifically
authorized delegates can read/send. - Every send rechecks conversation
state, membership, delegation and safety. - Closed/suspended
conversations reject messages. - Message idempotency is enforced by
database uniqueness. - A block cannot be overridden by a matchmaker or
tenant administrator. - Attachment access rechecks participant
authorization at download time. - Notification failure does not roll
back a persisted message. - External real-time delivery is
at-least-once; client deduplicates by message ID. - Message retention,
deletion and legal/safety hold policies must be defined before
production.

9.5 API

Base: /api/v1/chat POST /conversations GET /conversations GET
/conversations/{id} GET /conversations/{id}/messages?cursor=&limit= POST
/conversations/{id}/messages PUT /messages/{id} DELETE /messages/{id}
POST /conversations/{id}/read POST /conversations/{id}/mute POST
/conversations/{id}/archive POST /conversations/{id}/unarchive POST
/conversations/{id}/reports POST /messages/{id}/reports POST
/conversations/{id}/attachments/upload-session POST
/attachments/{id}/complete GET /attachments/{id}/download POST
/conversations/{id}/close

Use cursor pagination ordered by SentAtUtc and Id. Do not return
unbounded history. SignalR connection and group subscription require
authentication and per-conversation authorization. REST remains the
source for history and recovery after reconnect.

9.6 FRONTEND - Conversation list with unread counts. - Conversation
timeline and composer. - Sending, sent, delivered, read and failed
states as permitted. - Attachment preview/upload/download. - Typing
indicator and presence only where privacy allows. - Mute/archive/report
controls. - Retry failed messages without duplicates. -
Offline/reconnect and missed-message synchronization. - Escape user
content safely; prevent XSS. - Do not store message bodies in
shared/public caches.

9.7 PERMISSIONS CHAT.CONVERSATION.VIEW, CHAT.CONVERSATION.CREATE,
CHAT.MESSAGE.SEND, CHAT.MESSAGE.EDIT, CHAT.MESSAGE.DELETE,
CHAT.MESSAGE.READ, CHAT.ATTACHMENT.UPLOAD, CHAT.ATTACHMENT.DOWNLOAD,
CHAT.CONVERSATION.MUTE, CHAT.CONVERSATION.ARCHIVE, CHAT.REPORT.CREATE,
CHAT.MODERATION.VIEW, CHAT.MODERATION.MANAGE, CHAT.CONFIG.MANAGE,
CHAT.AUDIT.VIEW.

9.8 ACCEPTANCE CRITERIA CHAT-001 Shortlist alone never grants chat
access. CHAT-002 Only eligible members can create/retrieve a
conversation. CHAT-003 Every send rechecks participant, delegation and
safety. CHAT-004 Client retry does not duplicate a message. CHAT-005
Nonparticipant cannot read history or download attachment. CHAT-006
Delegated actor and represented member are recorded. CHAT-007
Closed/suspended conversation rejects messages. CHAT-008 Read receipts
update the correct participant only. CHAT-009 Attachment cannot be
downloaded before scan passes. CHAT-010 Expired signed URL is unusable.
CHAT-011 Block prevents subsequent communication. CHAT-012 Report
creates a restricted PrivacySafety case. CHAT-013 Pagination is stable
and bounded. CHAT-014 Reconnect synchronizes missed messages without
duplication. CHAT-015 Notification outage does not lose message.
CHAT-016 Message and outbox event commit atomically. CHAT-017 Message
deletion follows retention policy. CHAT-018 Tenant and branch scope is
enforced.

9.9 NFR AND JIRA Targets: send P95 <500 ms excluding provider delivery;
history/list P95 <500 ms for standard page; persist-before-delivery;
monitor queue lag, delivery failures, reconnect rate, attachment scan
failures and reports.

Stories: CHAT-01 domain/schema; CHAT-02 conversation eligibility;
CHAT-03 conversation APIs; CHAT-04 message send/idempotency; CHAT-05
history/pagination; CHAT-06 read receipts; CHAT-07 SignalR
auth/reconnect; CHAT-08 attachment pipeline; CHAT-09 PrivacySafety
integration; CHAT-10 Interest integration; CHAT-11 Notification
integration; CHAT-12 reports/moderation; CHAT-13 member UI; CHAT-14
delegated access; CHAT-15 audit, abuse and load tests.
```

## Project additions: cycle 2 (2026-12-14)

Added by lifecycle step 3 for cycle 2 ([cycle-2.md](../process/cycles/cycle-2.md)). Stories are in `jira/plan/backlog/15-chat.json`. Spec stories CHAT-07 (real-time; typing and presence later) and CHAT-11 are in scope; CHAT-16 (delivered state) and CHAT-17 (member status) are project additions.

| Rule code | Rule | Story |
|-----------|------|-------|
| `chat.member_status_required` | Both members must be Active (`IMemberStatusReader`) to open a conversation or send; checked on every send, failing closed. | CHAT-17 |
| `chat.neutral_refusal` | The other member's status is never named: `chat.not_available`; the caller's own restriction is `chat.restricted`. | CHAT-17 |
| `chat.delivered_monotonic` | `LastDeliveredSequence` only moves forward and never past `LastSequence`; reading implies delivered. | CHAT-16 |
| `chat.delivered_not_read` | The sender sees Sent or Delivered only; read state stays private (read receipts later). | CHAT-16 |
| `chat.notify_unmuted_only` | `chat.message_received` is requested only for unmuted, active conversations. | CHAT-11 |
| `chat.notify_no_content` | Notification requests carry the conversation id and sequence only; never text or names. | CHAT-11 |
| `chat.persist_before_notify` | Notifications and realtime pushes run from the outbox after the message commit; their failure never fails a send (CHAT-015). | CHAT-11, CHAT-07 |
| `chat.realtime_hint_only` | Topics `chat.message_sent`, `chat.conversation_changed`, `chat.messages_delivered` carry ids and sequences; clients fetch content through REST, which rechecks participation. | CHAT-07 |
| `chat.realtime_participants` | Pushes go only to the two participants' user groups; delegates keep polling this cycle. | CHAT-07 |
| `chat.sync_by_sequence` | Clients merge by sequence, drop duplicates and fetch after their highest sequence on reconnect (CHAT-014). | CHAT-07 |
| `chat.polling_fallback` | The 4-second thread and 10-second list polling run only while realtime is not connected. | CHAT-07 |

Route added: `POST /api/chat/conversations/{id}/delivered` (`SignedIn`, participant or delegate). Conversation responses gain `counterpartDeliveredSequence`. Event added: `MessagesDelivered` (`ChatEventTypes`). Migration: `AddDeliveredSequence`. Real-time transport: the platform realtime socket (`IRealtimePublisher`, hub `/hubs/realtime`, BL-20-08), not a chat-specific hub.
