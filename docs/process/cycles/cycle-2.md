# Cycle 2: scope and implementation plan

Lifecycle step 3 ([DELIVERY-LIFECYCLE.md](../DELIVERY-LIFECYCLE.md)), written 2026-12-14. Theme: faster communication. Inputs:

- the owner's scope decisions of 2026-12-14 (Notification core slice, event bus socket, real-time push socket);
- the "Cycle 2 candidates" in [gaps.md](../../market/gaps.md) section 8 (CY2-1 to CY2-10; CY2-8 without suppression lists);
- open items in [notification-brick.md](../../gaps/notification-brick.md) and [chat-brick.md](../../gaps/chat-brick.md);
- the P0 list in [missing-parts-2026-12-12.md](../../reports/missing-parts-2026-12-12.md) (P0-5 for Chat; "No SignalR"; "reliable per-subscriber outbox delivery").

The stories, with acceptance criteria, requirements per layer (UX, UI, Frontend, Backend, Database, Docker image, Deployment, Publish, Traffic controller, Resource controller; the `layers` object in the JSON), rule codes, permissions, privacy notes, events, error codes, contracts, migrations and tests, are in:

- `jira/plan/backlog/14-notification.json` (new): NTF-15, NTF-01, NTF-02, NTF-08, NTF-03, NTF-10, NTF-07, NTF-18, NTF-17
- `jira/plan/backlog/15-chat.json` (new): CHAT-17, CHAT-16, CHAT-11, CHAT-07
- `jira/plan/backlog/03-integration-release.json`: BL-20-05 (rewritten as the event bus socket), BL-20-08, BL-20-09 (EPIC-20 System Integration) and BL-23-06 (EPIC-23 DevOps). The platform stories stay in this file because EPIC-20 already holds BL-20-05 "Deliver integration events between bricks" and the other socket plug-ins; a separate realtime file would split one epic over two files.
- `jira/plan/backlog/12-interest.json`: INT-44

Story ids reuse the spec's NTF and CHAT numbers where the spec story matches (NTF-01, -02, -03, -07, -08, -10; CHAT-07, CHAT-11) and continue after the spec's last number for project additions (NTF-15 to NTF-18, CHAT-16, CHAT-17). Where a spec story is only partly delivered, the JSON says which part.

The Markdown is generated into `docs/backlog/` by `npm run jira:backlog`. Rules are also added to each brick's spec under "Project additions: cycle 2", and to each brick's gap file under "Cycle 2".

## 1. Scope

| Item | Stories | Owning brick or block | Implemented by | Contracts and other bricks touched |
|------|---------|-----------------------|----------------|------------------------------------|
| CY2-1 Event bus and notification inbox | BL-20-05, NTF-01, NTF-17 | Integrations (bus socket), 18 Notification | `integration-architect` (BL-20-05), `notification-brick` (NTF-01, NTF-17) | New bus socket `IEventBus` / `IIntegrationEventHandler` / `IntegrationEvent`. New SharedKernel `NotificationRequest` and `INotificationRequestPublisher` (implemented by 18). NTF-17 edits one producer file each in 01, 02, 03, 05, 08 and System 01. |
| CY2-2 Notification centre and bell | NTF-07 | 18 Notification | `notification-brick` | New `notificationsApi`, `notificationKeys` in `@matrimony/api-client`; `NotificationBell`, `NotificationItemCard` in `@matrimony/ui`; Public Portal `/notifications`. |
| CY2-3 Real-time push | BL-20-08, BL-20-09, BL-23-06 | Integrations (realtime socket), `deploy/` | `integration-architect` (BL-20-08, BL-20-09), `platform-engineer` (BL-23-06) | New realtime socket `IRealtimePublisher`; new project `Matrimony.Integrations.SignalR`; api-client `realtime/`. |
| CY2-4 Preferences, security always on | NTF-03 | 18 Notification | `notification-brick` | Uses `IConsentReader` (17) and new `MarketingConsentPurposes`. Public Portal `/notifications/preferences`. |
| CY2-5 Quiet hours and time zone | NTF-10 | 18 Notification | `notification-brick` | None. |
| CY2-6 Chat push and delivered state | CHAT-07, CHAT-16, CHAT-11, CHAT-17 | 09 Chat | `chat-brick` | Uses `IRealtimePublisher`, `INotificationRequestPublisher`, `IMemberStatusReader` (02, existing). Adds `ChatEventTypes.MessagesDelivered`. |
| CY2-7 Interest alerts, grouped | INT-44, NTF-18 | 07 Interest, 18 Notification | `interest-brick` (INT-44), `notification-brick` (NTF-18) | Uses `INotificationRequestPublisher`. |
| CY2-8 Contact-method consent (no suppression lists) | NTF-03 | 18 Notification | `notification-brick` | `IConsentReader`. |
| CY2-9 Retry, backoff, transient vs permanent | NTF-08, NTF-15 | 18 Notification, Integrations | `notification-brick` (NTF-08), `integration-architect` (NTF-15) | Additive `NotificationReceipt.FailureKind`, `FailureCode`. |
| CY2-10 Minimal templates | NTF-02 | 18 Notification | `notification-brick` | None. |

18 stories, 57 points *(estimate)*:

| Agent | Stories | Points |
|-------|---------|--------|
| `integration-architect` | NTF-15 (2), BL-20-05 (5), BL-20-08 (5), BL-20-09 (3) | 15 |
| `notification-brick` | NTF-01 (5), NTF-02 (3), NTF-08 (3), NTF-03 (3), NTF-10 (2), NTF-07 (5), NTF-18 (2), NTF-17 (3) | 26 |
| `chat-brick` | CHAT-17 (2), CHAT-16 (2), CHAT-11 (2), CHAT-07 (5) | 11 |
| `interest-brick` | INT-44 (2) | 2 |
| `platform-engineer` | BL-23-06 (3) | 3 |

### Where the points come from (lifecycle rule: at least half from existing gaps and findings)

| Source | Stories | Points |
|--------|---------|--------|
| Open items in `docs/gaps/notification-brick.md` (P0 and P1 rows, contradictions 1, 2, 4, 5) | NTF-15, NTF-01, NTF-02, NTF-08, NTF-03, NTF-10, NTF-07, NTF-18, NTF-17 | 28 |
| Open items in `docs/gaps/chat-brick.md` (Real-time, Notifications rows) | CHAT-07, CHAT-11, BL-20-08, BL-20-09 | 15 |
| Missing-parts P0-5 (Chat ignores member status) | CHAT-17 | 2 |
| New market gaps and platform enablers | BL-20-05, CHAT-16, INT-44, BL-23-06 | 12 |
| **Existing gaps and findings** | | **45 of 57 (79 %)** |

QA findings: the only finding still open from cycle 1, QA-20261213-6 (interest status on search cards), is not about communication and stays in the Search backlog.

### Decisions taken in this step

- **D1. The bus is a socket, not a brick.** Bricks never reference each other, so a "bus brick" would be referenced by every brick and break that rule. The bus lives in `Matrimony.Integrations.Abstractions/Messaging` (`IEventBus`, `IIntegrationEventHandler`, `IntegrationEvent`), like the other vendor sockets, because the production adapter is a vendor (Azure Service Bus or RabbitMQ, owner request R-38). `Matrimony.Integrations` provides `InProcessEventBus` (`Integrations:EventBus = InProcess`). The envelope carries `EventId`, `EventType` (`<module>.<event>.v<n>`), `SchemaVersion`, `SourceModule`, `OccurredOn`, `TenantId`, `CorrelationId` and a `PayloadJson` of at most 64 KB with ids and codes only. Payload records for cross-brick events live in SharedKernel; the socket stays free of SharedKernel references.
- **D2. Brick outboxes and the existing `I<Brick>EventSubscriber` fan-out: migrate incrementally.**
  - Every brick keeps writing its outbox row in the same save as the business change (unchanged), and publishes only from its outbox dispatcher after commit (rule `bus.after_commit`).
  - **This cycle** only one event type rides the bus: `notification.requested.v1`, produced by every notification producer through `INotificationRequestPublisher` and consumed by the Notification brick's inbox. Notification also publishes `notification.created.v1` (no subscriber yet), so the broker topology is exercised.
  - **Later**, brick by brick, each outbox dispatcher publishes `<brick>.<event>.v1` to the bus and each consumer's `I<Brick>EventSubscriber` becomes an `IIntegrationEventHandler` with its own inbox. Order: PrivacySafety (consumed by Chat, Profile, Search), Interest (Chat), Profile and Member (Search, Onboarding), Preferences (Onboarding), Payment (Subscription), Tenant, then Chat and Shortlist. The SharedKernel `I<Brick>EventSubscriber` of a brick is retired when its last consumer has moved.
  - **Why incrementally:** (1) the in-process adapter gives the same runtime behaviour as today, so moving everything now adds risk with no gain until a broker or a second process exists; (2) there are no HTTP or integration tests yet (missing-parts P0-8), so a big-bang move of 11 outboxes and about 15 subscribers could break cross-brick flows silently; (3) each move touches the producer brick and every consumer brick, which would need most brick agents at once, against the three-agent limit; (4) notifications are the one flow that needs per-subscriber de-duplication now (gaps: a source outbox retry can notify twice).
- **D3. Producers call a SharedKernel contract, not the bus.** `INotificationRequestPublisher.PublishAsync(NotificationRequest)` is implemented by the Notification brick as "serialize and publish `notification.requested.v1`". Producers never build envelopes, and when the bus moves to a broker only the adapter changes. Producers pass `SourceEventId` = their outbox message id (or a deterministic id from `GuidExtensions.ToDeterministicGuid` when they have no outbox), so retries de-duplicate in the inbox.
- **D4. One-time secrets stay out of the brick.** OTP, contact verification, password reset and tenant invitation messages carry a code or token. The brick stores and retries everything it receives, so these stay on the direct secret path (`IOtpDelivery`, and `INotificationDispatcher` only in `ChallengeDelivery` and `InvitationIssuer`); NTF-15 masks their log lines. An architecture test (NTF-17) keeps that allowlist closed.
- **D5. Real-time design.**
  - Socket `IRealtimePublisher` (`PublishToUserAsync`, `PublishToUsersAsync`) in `Integrations.Abstractions/Realtime`.
  - SignalR adapter in a new project `Matrimony.Integrations.SignalR` (it needs the ASP.NET Core framework reference); only the API host maps `/hubs/realtime`. The MCP host uses `NullRealtimePublisher`.
  - Connections join only `user:{sub}`; the hub has no client methods this cycle.
  - JWT from the `access_token` query string on `/hubs/realtime` only, through `IPostConfigureOptions<JwtBearerOptions>`, so Identity does not change. `CloseOnAuthenticationExpiration` ends a connection when its 15-minute token expires.
  - Payloads are hints (ids, sequences, counts, type codes; at most 4 KB). Content is always fetched through the REST API, which re-authorizes.
  - Clients use WebSockets with `skipNegotiation`, so no sticky sessions; when WebSockets fail, the portal polls REST at the old intervals.
  - Redis backplane (`Integrations:RealtimeBackplane = Redis`) is required when the API has more than one replica (it has 2-6).
- **D6. Entity names.** The spec's `Notification` entity is `UserNotification` (CLAUDE.md: an entity is never named like its brick); `NotificationEventInbox` is `NotificationInboxEntry`; quiet hours and time zone live in `NotificationRecipientSetting`.
- **D7. Permissions.** All cycle 2 member routes use `SignedIn` and filter by the caller (recipient only), like Chat. The 13 `NOTIFICATION.*` permissions are seeded in Identity when the admin routes arrive (later), so cycle 2 needs no Identity migration.
- **D8. Recipient contacts.** External deliveries carry the recipient user id. Every external channel still goes to the logging adapter, so no address is needed. `IRecipientContactReader` (verified email or phone, locale; implemented by Identity) is added with the first real provider (R-02 to R-05).
- **D9. Existing backlog items.**
  - BL-20-05 is rewritten as the bus story.
  - BL-15-01, BL-15-07 and BL-15-08 get a progress line pointing to BL-20-08 and CHAT-07, NTF-03 and NTF-10, and NTF-07. They are not deleted, so their Jira issues keep their history.
  - Journey stories JP5-01 (real-time chat) and JP7-04 (notifications) are set to `implemented` when CHAT-07 and NTF-07 are verified in step 6.
- **D10. Planned UX entries.** `check:ux` used to fail on a UX entry without a screen. `scripts/uxStandards.mjs` now accepts `"planned": "<story ids>"` on such entries and fails when a planned screen already exists, so the flag is removed when the screen lands. `/notifications` and `/notifications/preferences` are planned entries.
- **D11. Chat alerts are generic.** `chat.message_received` says "New message from a connection", with no names or text, on every channel. This avoids a display-name contract and keeps lock screens private.
- **D12. Push channel.** There is no device-token registration this cycle, so Push is left out of `Notification:Channels:Enabled` in every environment. Push preferences are stored but not offered. Device registration comes with R-05.

### Owner decisions opened (defaults let work continue)

These are in [OWNER-REQUESTS.md](../../requests/OWNER-REQUESTS.md).

| # | Decision | Default used |
|---|----------|--------------|
| R-38 | Message broker: Azure Service Bus or RabbitMQ, and when | In-process bus until a second process consumes events; then Azure Service Bus Standard (fits the Azure plan in R-06) |
| R-39 | Redis for the SignalR backplane (or Azure SignalR Service) | The same managed Redis as R-06 and R-25 (`matrimony-redis-connection`), channel prefix `matrimony-realtime`; one dev pod without a backplane |
| R-40 | Push provider route: Expo push service or FCM and APNs directly (with R-05); confirm R-02 to R-04 accounts for external delivery | Expo push service behind the Push channel socket; Email, Sms and Push stay on the masked logging adapter until the accounts exist |
| R-41 | Quiet hours default | On, 22:00 to 07:00, in Asia/Kolkata unless the member picks a zone; Security and Urgent bypass |
| R-42 | Channel defaults per category, and WhatsApp service messages | Service: in-app and push on; email and SMS off. Marketing: off everywhere and needs consent. WhatsApp: off for every category until opt-in wording exists |
| R-43 | Alert caps | interest.received at most 3 external sends an hour (then grouped in-app only); chat at most 1 per conversation per 10 minutes; saved-search matches 1 a day |
| R-44 | English wording of the seeded templates, and legal review of the security wording | Seeded en-IN wording in NTF-02; security texts marked for review |
| R-45 | Notification retention | In-app notifications and delivery records 90 days; inbox de-duplication entries 30 days |
| R-46 | Show "Delivered" to the sender in chat | Yes; read receipts stay private (CY2-13 later) |

## 2. SharedKernel and socket contracts

All are new files, one type per file, except those marked "edit". They are added in wave 0.

| Contract | File | Signature | Implemented by | Used by |
|----------|------|-----------|----------------|---------|
| `IEventBus` | `Integrations.Abstractions/Messaging/IEventBus.cs` | `Task PublishAsync(IntegrationEvent integrationEvent, CancellationToken cancellationToken)` | `InProcessEventBus` (BL-20-05) | 18 Notification |
| `IIntegrationEventHandler` | `Integrations.Abstractions/Messaging/IIntegrationEventHandler.cs` | `string EventType { get; }`, `string SubscriberName { get; }`, `Task HandleAsync(IntegrationEvent integrationEvent, CancellationToken cancellationToken)` | 18 (`NotificationRequestedHandler`) | bus adapters |
| `IntegrationEvent` | `Integrations.Abstractions/Messaging/IntegrationEvent.cs` | record `(Guid EventId, string EventType, int SchemaVersion, string SourceModule, DateTimeOffset OccurredOn, Guid? TenantId, string? CorrelationId, string PayloadJson)` | (record) | publishers, handlers |
| `IRealtimePublisher` | `Integrations.Abstractions/Realtime/IRealtimePublisher.cs` | `Task PublishToUserAsync(Guid userId, RealtimeMessage message, CancellationToken cancellationToken)`; `Task PublishToUsersAsync(IReadOnlyCollection<Guid> userIds, RealtimeMessage message, CancellationToken cancellationToken)` | `SignalRRealtimePublisher`, `NullRealtimePublisher` (BL-20-08) | 18, 09 |
| `RealtimeMessage` | `Integrations.Abstractions/Realtime/RealtimeMessage.cs` | record `(string Topic, string PayloadJson, DateTimeOffset OccurredOn)` | (record) | 18, 09, api-client |
| `RealtimeTopics` | `Integrations.Abstractions/Realtime/RealtimeTopics.cs` | `NotificationCreated = "notification.created"`, `NotificationUnreadChanged = "notification.unread_changed"`, `ChatMessageSent = "chat.message_sent"`, `ChatConversationChanged = "chat.conversation_changed"`, `ChatMessagesDelivered = "chat.messages_delivered"` | (constants) | 18, 09, api-client copy |
| `NotificationFailureKind` | `Integrations.Abstractions/Notifications/NotificationFailureKind.cs` | enum `None, Transient, Permanent` | (enum) | adapters, 18 |
| `NotificationReceipt` (edit) | `Integrations.Abstractions/Notifications/NotificationReceipt.cs` | add `NotificationFailureKind FailureKind = NotificationFailureKind.None, string? FailureCode = null` | adapters | 18 |
| `NotificationTemplateCodes` (edit) | `Integrations.Abstractions/Notifications/NotificationTemplateCodes.cs` | add `ChatMessageReceived = "chat.message_received"` | (constants) | 09, 18 |
| `NotificationRequest` | `SharedKernel/Notifications/NotificationRequest.cs` | record `(string SourceModule, Guid SourceEventId, Guid RecipientUserId, string TypeCode, IReadOnlyDictionary<string, string> Variables, string? DeepLink, string? GroupKey, Guid? TenantId, Guid? ActorUserId, DateTimeOffset OccurredOn)` | (record) | producers, 18 |
| `INotificationRequestPublisher` | `SharedKernel/Notifications/INotificationRequestPublisher.cs` | `Task PublishAsync(NotificationRequest request, CancellationToken cancellationToken)` | 18 Notification (`BusNotificationRequestPublisher`) | 01, 02, 03, 05, 07, 08, 09, System 01 |
| `NotificationSourceModules` | `SharedKernel/Notifications/NotificationSourceModules.cs` | constants `Identity`, `Member`, `Profile`, `Search`, `Interest`, `Shortlist`, `Chat`, `Onboarding` (lower-case values) | (constants) | producers |
| `MarketingConsentPurposes` | `SharedKernel/Safety/MarketingConsentPurposes.cs` | `Email = "MARKETING_EMAIL"`, `Sms = "MARKETING_SMS"`, `WhatsApp = "MARKETING_WHATSAPP"` (same values as the PrivacySafety seed) | (constants) | 18 |
| `GuidExtensions` | `SharedKernel/Extensions/GuidExtensions.cs` | `Guid ToDeterministicGuid(this string seed)` (UUID v5 over a fixed platform namespace) | (extension) | producers without an outbox |
| `ChatEventTypes` (edit) | `SharedKernel/Chat/ChatEventTypes.cs` | add `MessagesDelivered` | 09 | 09 realtime relay |
| `IConsentReader`, `IMemberStatusReader` | existing | unchanged | 17, 02 | new consumers 18, 09 |

## 3. Migrations

| Brick | Migration | Change | Story |
|-------|-----------|--------|-------|
| 18 Notification | `AddNotificationCore` | Drop the empty `NotificationMessages` placeholder (fails if it has rows); add `UserNotifications`, `NotificationDeliveries`, `NotificationInboxEntries` (unique source identity), `NotificationOutboxMessages`, sequence `NotificationNumbers` | NTF-01 |
| 18 Notification | `AddNotificationTemplates` | `NotificationTemplates` with the one-published-version filtered unique index and en-IN seed | NTF-02 |
| 18 Notification | `AddNotificationDeliveryRetry` | `NextAttemptOn`, `LeaseExpiresOn`, `FailureKind`, `RowVersion` on deliveries; index (Status, NextAttemptOn) | NTF-08 |
| 18 Notification | `AddNotificationPreferences` | `NotificationPreferences`, `NotificationRecipientSettings` | NTF-03, NTF-10 |
| 18 Notification | `AddNotificationGrouping` | `GroupKey`, `GroupCount`, `LastOccurredOn` on notifications; `MergedIntoNotificationId` on inbox entries | NTF-18 |
| 09 Chat | `AddDeliveredSequence` | `ConversationPreferences.LastDeliveredSequence`, `LastDeliveredOn`; backfill from `LastReadSequence` | CHAT-16 |
| others | none | Identity, Member, Profile, Search, Shortlist, Interest, Onboarding: no schema change | — |

Each migration is added with `./scripts/database.ps1 add <Name> -Brick <Brick>` inside the owning agent's worktree, in the order above. The Notification migrations come from one agent in sequence, so the snapshot never conflicts.

## 4. Implementation order and file ownership

Agents run in parallel worktrees, at most three at a time, and no two agents may edit the same file in the same wave.

### Wave 0: contracts (main session, one commit on `main` before any worktree is created)

1. Add the socket and SharedKernel files from section 2 (new files plus the three edits).
2. Add the new non-400 codes to `src/Host/Matrimony.Api/Errors/BusinessRuleStatusCodes.cs`. Unknown codes already default to 400.
   - `notification.not_found` 404
   - `notification.concurrent_change` 409
3. Check with `dotnet build Matrimony.sln` (0 warnings). Interfaces without an implementation still build. Commit, then create the worktrees from this commit.

### Wave 1: three agents in parallel

| Agent | Stories (in this order) | Owns these paths | Must not touch |
|-------|-------------------------|------------------|----------------|
| `integration-architect` | NTF-15, BL-20-05, BL-20-08, BL-20-09 | `src/BuildingBlocks/Matrimony.Integrations/**`; new `src/BuildingBlocks/Matrimony.Integrations.SignalR/**`; new `tests/Matrimony.Integrations.Tests/**`; `src/Host/Matrimony.Api/Composition/PlatformServiceRegistration.cs`, `ApplicationPipeline.cs`, `Matrimony.Api.csproj`; the hosts' `appsettings.json` and `appsettings.Development.json` (`Integrations` section only); `packages/api-client/src/realtime/**`, `packages/api-client/package.json`; `apps/public-portal/src/app/_layout.tsx` (one hook call); `src/BuildingBlocks/Matrimony.Integrations/README.md` | any brick; `Matrimony.Integrations.Abstractions` (wave 0 owns it) |
| `notification-brick` | NTF-01, NTF-02, NTF-08 | `src/Bricks/18.Notification/**`; new `tests/Matrimony.Notification.Tests/**` | producers' files (wave 3); `packages/**` (wave 2) |
| `chat-brick` | CHAT-17, CHAT-16, CHAT-11 | `src/Bricks/09.Chat/**`; `tests/Matrimony.Chat.Tests/**`; `packages/api-client/src/apis/chatApi.ts`, `chatKeys.ts`, chat types; `apps/public-portal/src/app/chat/**`, `components/chat/**`, `hooks/useChat*.ts` | realtime client files (integration-architect) |

### Wave 2: three agents in parallel (after the wave 1 merges)

| Agent | Stories (in this order) | Owns these paths | Must not touch |
|-------|-------------------------|------------------|----------------|
| `notification-brick` | NTF-03, NTF-10, NTF-18, NTF-07 | `src/Bricks/18.Notification/**`; `tests/Matrimony.Notification.Tests/**`; new `packages/api-client/src/apis/notificationsApi.ts`, `notificationKeys.ts` and notification types; new `packages/ui/src/components/navigation/NotificationBell.tsx`, `packages/ui/src/components/engagement/NotificationItemCard.tsx`, `packages/ui/src/components/account/NotificationPreferencesPanel.tsx` and their props types; `packages/ui/src/components/navigation/NavigationShell.tsx` (optional `headerAccessory` slot); new `apps/public-portal/src/app/notifications/**`, `components/notifications/**`, notification hooks, mappers, helpers and form types; `apps/public-portal/src/constants/navigationItems.ts`; `apps/public-portal/src/app/_layout.tsx` (bell slot); `design/ux/uxStandards.json` (remove `planned` from the two entries when the screens land) | chat and interest files |
| `chat-brick` | CHAT-07 | same paths as wave 1 | `NavigationShell`, notification files |
| `platform-engineer` | BL-23-06 | `deploy/**`, `.github/workflows/**` (only if the validate step changes) | `src/**`, `apps/**` |

### Wave 3: two agents in parallel

| Agent | Stories | Owns these paths | Must not touch |
|-------|---------|------------------|----------------|
| `notification-brick` | NTF-17 | Exactly these producer files and the unit tests that construct them. Identity: `CredentialWriter.cs`, `PasswordChangedNotice.cs`. Member: `MemberNotificationSubscriber.cs`. Profile: `ProfileNotificationSubscriber.cs`, `PhotoAccessNotificationSubscriber.cs`. Search: `SavedSearchAlertRunner.cs`. Shortlist: `ShortlistNotificationSubscriber.cs`. Onboarding: `OnboardingNotifier.cs`. Plus `tests/Matrimony.Notification.Tests/Architecture/**`. | any other file in those bricks; Interest |
| `interest-brick` | INT-44 | `src/Bricks/07.Interest/**`; `tests/Matrimony.Interest.Tests/**`; Public Portal interests hooks | notification files |

NTF-17 is done by `notification-brick` rather than six brick agents. Each change is a few lines in one subscriber file per brick, the same mechanical pattern everywhere, and no brick has other work this cycle. Its file list is closed: anything outside it goes back to the main session.

### Files shared across agents (handle with care)

| File | Who adds to it | Rule |
|------|----------------|------|
| `Matrimony.sln` | integration-architect (`Matrimony.Integrations.SignalR`, `Matrimony.Integrations.Tests`), notification-brick (`Matrimony.Notification.Tests`) | Additive project entries only; the main session resolves the conflict at merge. |
| `packages/api-client/src/index.ts` | integration-architect (realtime exports), chat-brick (new chat types), notification-brick (wave 2: `notificationsApi`, `notificationKeys`, types) | Additive export lines only, each in its alphabetical place. |
| `packages/ui/src/index.ts` | notification-brick (wave 2) | Additive lines only. |
| `apps/public-portal/src/app/_layout.tsx` | integration-architect (wave 1: `useRealtimeConnection()`), notification-brick (wave 2: bell slot) | Different waves, so no conflict. |
| `src/BuildingBlocks/Matrimony.SharedKernel/**`, `Matrimony.Integrations.Abstractions/**`, `BusinessRuleStatusCodes.cs` | wave 0 only | Agents do not edit them. A missing member is reported to the main session, which adds it on `main` and asks the agents to rebase. |
| Host `Composition/` classes | integration-architect only (`PlatformServiceRegistration`, `ApplicationPipeline`) | Bricks register their handlers, publishers and jobs in their own `*Registration` classes. |
| `design/tokens/screens.json` | nobody in step 5 | The main session adds the Notifications and Notification settings screens after the merge, then runs `npm run design:build`. |
| `jira/plan/**` and generated `REQUIREMENTS.md` | main session only | Set story `status` after each merge, then run `npm run jira:requirements` and `npm run jira:backlog`. |
| `demo/**` | nobody in step 5 | Playwright scenarios are written in step 6 by `e2e-tester`. |

### Merge order

1. **Wave 1:** `integration-architect` first (sockets and adapters), then `notification-brick` (implements `INotificationRequestPublisher`), then `chat-brick`. CHAT-11 resolves `INotificationRequestPublisher` at startup. If Chat merged first, the API host would fail at dependency injection even though the build passes.
2. **Wave 2:** `platform-engineer` at any point, then `notification-brick`, then `chat-brick`.
3. **Wave 3:** `notification-brick` (NTF-17), then `interest-brick` (INT-44), in either order.
4. After each merge, the main session runs `dotnet build Matrimony.sln` (0 warnings), `dotnet test Matrimony.sln`, `npm run typecheck`, `npm run check:rules` (0), `npm run check:ux` (0) and `./scripts/database.ps1 update`. Then `code-quality-reviewer` checks the merged work. NTF-01, BL-20-05, BL-20-08 and NTF-17 are reviewed at opus/high, because they are cross-brick contracts and security work.

## 5. Step 4 (integrations)

Two new sockets and one socket change, all by `integration-architect` in wave 1:

| Need | Socket | Development adapter | Real adapter | Status |
|------|--------|---------------------|--------------|--------|
| Integration events between bricks | `IEventBus` (new) | `InProcessEventBus` (`Integrations:EventBus = InProcess`) | Azure Service Bus or RabbitMQ (R-38) | New |
| Push to open portals | `IRealtimePublisher` (new) | `SignalRRealtimePublisher` in the API host (SignalR is part of ASP.NET Core, so this is also the production adapter), `NullRealtimePublisher` (`Realtime = None`) | Same adapter plus the Redis backplane (R-39); Azure SignalR Service is an option | New |
| Transient vs permanent send failures | `NotificationReceipt.FailureKind` (additive) | `LoggingNotificationChannel` (masked) | Email, SMS, WhatsApp, Push providers (R-02 to R-05, R-40) | Changed |
| Delivery worker, retention and outbox jobs | `IBackgroundJobScheduler` | in-process | Hangfire (BL-20-02) | Exists |
| Template and preference caching | `ICacheStore` | memory | Redis (BL-20-01) | Exists |

Owner needs are R-38 to R-40 in `OWNER-REQUESTS.md`. Without them, everything works locally on the development adapters.

## 6. Platform delivery

This sums up layers 6 to 10 of every story. The `deploy/` tree exists (Docker images, compose, Kustomize overlays, Envoy Gateway API routes, HPA, PDB, NetworkPolicies, migration Job, ExternalSecrets); BL-23-06 changes it.

| Layer | Cycle 2 impact |
|-------|----------------|
| Docker image | API image: no new port (the hub uses 8080). New environment variables `Integrations__EventBus` (InProcess), `Integrations__Realtime` (SignalR), `Integrations__RealtimeBackplane` (Redis outside dev), and `ConnectionStrings__Redis` (already provided). The image must keep ICU and time zone data for quiet hours (no `InvariantGlobalization`). MCP image: `Integrations__Realtime=None`. Portal images: no change; the hub URL derives from `EXPO_PUBLIC_API_URL`. |
| Deployment: config and secrets | `Notification:Channels:Enabled` ([InApp, Email, Sms]), `Notification:Retry:*`, `Notification:Retention:Days`, `Notification:DefaultTimeZone`, `Notification:QuietHours:*`, `Notification:DefaultLocale`. No new secret this cycle; a broker connection (`matrimony-bus-connection`) arrives with R-38. |
| Deployment: migration order | 1. Notification `AddNotificationCore`, `AddNotificationTemplates`, `AddNotificationDeliveryRetry`, `AddNotificationPreferences`, `AddNotificationGrouping`. 2. Chat `AddDeliveredSequence`. The existing migration Job runs them before the API rollout. All are additive except the drop of the empty placeholder table. |
| Deployment: API order | Notification (implements the publisher) and the sockets before or together with Chat and Interest; in the monolith this is one release, so the order matters for merges and partial rollbacks. |
| Deployment: feature flags | Realtime kill switch `Integrations__Realtime=None` (portals poll). The notification tab and bell can be hidden through the portal-ui `hideTabs` setting. External channels are controlled by `Notification:Channels:Enabled`. |
| Deployment: rollback | Roll back consumers first (Interest, Chat, the producers of NTF-17), then Notification, then the sockets. Schema changes are additive, so redeploying the previous build is enough. The placeholder drop cannot be undone, but that table was empty. |
| Publish | Web: next Public Portal deploy. Android and iOS: all portal changes are JavaScript (the SignalR client included), so an EAS Update is enough; `expo-doctor` must pass. Release notes are in each story's `publish` layer. |
| Traffic controller | New `HTTPRoute` `matrimony-api-realtime` for `/hubs` on the API, portal and staff hostnames: WebSocket upgrade, no request timeout, 15-minute idle timeout, 30 connects a minute per client, CORS as the API, `access_token` redacted from access logs. New REST routes stay under `/api/notifications` and `/api/chat` (existing prefixes and limits, `no-store`). Polling falls from about 15 requests a minute per open chat thread to one fetch per message. |
| Resource controller | API memory request +128 Mi and limit +256 Mi for connections (about 20 KB each, at most 5,000 per pod). HPA stays at 2-6 replicas on CPU and memory; a connection-count metric is later. PDB minAvailable 1 unchanged. `preStop` 10 s and `terminationGracePeriodSeconds` 30 so connections drain during rollouts. Clients reconnect with jittered backoff. NetworkPolicy allows API egress to Redis. New recurring jobs (delivery sweep every minute, retention daily at 03:00 UTC, Notification outbox sweep) run on `IBackgroundJobScheduler` inside the API. They are lease-protected and idempotent, so they need **no Kubernetes CronJob**. |

## 7. Test plan summary

- **Unit** (in each test project):
  - Notification (new project `tests/Matrimony.Notification.Tests`): intake and inbox de-duplication, `NotificationTypeCatalogue`, `TemplateRenderer` and lifecycle, `RetrySchedule` and the delivery lease, `PreferenceRules`, `ConsentGate`, `QuietHoursWindow`, grouping and caps, the centre service, the realtime relay, and the `INotificationDispatcher` allowlist architecture test.
  - Integrations (new project `tests/Matrimony.Integrations.Tests`): `InProcessEventBus`, `RecipientMask`, `ProviderFailureClassifier`, the realtime group naming and token path filter, and the null adapter.
  - Chat: eligibility with member status, `MarkDelivered`, `ChatNotificationSubscriber`, `ChatRealtimeSubscriber`.
  - Interest: `InterestNotificationSubscriber` routes.
  - Producers touched by NTF-17: each subscriber with a fake publisher.
- **API** (step 6 or the agents): one scenario list per story (`tests.api`), including recipient-only access, de-duplication through an outbox retry, the hub refusing a missing or revoked token, and a third member receiving nothing.
- **Playwright** (step 6, `e2e-tester`), the journeys in each story's `tests.e2e`:
  - the bell updates live when an interest arrives, and within 60 s with the hub blocked;
  - grouped interests;
  - preferences with Security always on, and quiet hours that persist;
  - live chat between two contexts, reconnect without duplicates, polling fallback, Delivered;
  - staff approval reaching the member's bell;
  - the compose stack running live.

## 8. Later (recorded, not specified)

Digests (CY2-14), suppression lists (opt-out, bounce, complaint), provider webhooks and delivery receipts (NTF-09), Metadata Portal template and provider administration (NTF-11, NTF-12), dead-letter replay tooling (NTF-13), family or guardian copies (CY2-11), staff alerts in the Data Entry Portal (CY2-12), read receipts (CY2-13), typing and presence, realtime for delegates, the 13 `NOTIFICATION.*` permissions with the admin routes, `IRecipientContactReader` with the first real provider, device-token registration for push (R-05, R-40), `MemberDeletionRequested` clean-up in Notification, and moving the other brick outboxes onto the bus (D2).
