# 18 - Notification

**Group:** Trust & Platform
**Main entities:** `UserNotification`, `NotificationDelivery`, `NotificationInboxEntry`
**REST route:** `/api/notifications`
**MCP tool prefix:** `notification_`

## Responsibility

The single place where platform events become notifications: intake from the event bus with de-duplication, the type catalogue (category, priority, channels, variables, deep links), stored in-app items, and queued external deliveries (Email, SMS, WhatsApp, push) sent through the `INotificationDispatcher` socket.

Detailed requirements: [REQUIREMENTS.md](REQUIREMENTS.md). Spec: [docs/specs/18-notification.md](../../../docs/specs/18-notification.md). Gaps: [docs/gaps/notification-brick.md](../../../docs/gaps/notification-brick.md).

## How a notification is created (NTF-01)

1. A producer brick calls `INotificationRequestPublisher.PublishAsync(NotificationRequest)` (SharedKernel). It never builds envelopes or picks channels.
2. `BusNotificationRequestPublisher` serializes the request into the integration event `notification.requested.v1` on `IEventBus`. The event id is deterministic over the source identity (`NotificationRequestExtensions.ToEventId`).
3. `NotificationRequestedHandler` (`IIntegrationEventHandler`, subscriber `notification.inbox`) passes it to `NotificationIntake`:
   - `NotificationInboxEntry` is unique on (SourceModule, SourceEventId, RecipientUserId, TypeCode). A repeat is acknowledged (`DuplicateCount`), never processed again; a race at save is acknowledged the same way.
   - `NotificationRequestRules` checks the type against `NotificationTypeCatalogue` (`notification.unknown_type`), the deep link against the type's patterns (`notification.invalid_deep_link`) and the 4 KB payload limit (`notification.payload_too_large`). A refused request stores a `Rejected` inbox entry and nothing else.
   - `NotificationBuilder` creates the `UserNotification` (`NTF-` number from the `notification.NotificationNumbers` sequence) with one `NotificationDelivery` per resolved channel (`DeliveryChannelRules`: the type's default channels that `Notification:Channels:Enabled` allows; InApp is always kept and is `Delivered` when stored).
   - Notification, deliveries, inbox entry and the `NotificationCreated` outbox message are saved together (`notification.persist_before_send`).
4. `NotificationOutboxDispatcher` publishes `notification.created.v1` to the bus after commit (enqueued on save, swept every minute by `NotificationSchedule`).

## Producers (NTF-17)

| Source | Class | Types |
|--------|-------|-------|
| Identity | `CredentialWriter` with `PasswordChangedNotice` | `identity.password_changed` |
| Member | `MemberNotificationSubscriber` | `member.*` |
| Profile | `ProfileNotificationSubscriber`, `PhotoAccessNotificationSubscriber` | `profile.*` |
| Search | `SavedSearchAlertRunner` | `search.new_matches` |
| Shortlist | `ShortlistNotificationSubscriber` | `shortlist.reminder` |
| Chat | `ChatNotificationSubscriber` | `chat.message_received` |
| Onboarding system | `OnboardingNotifier` | `onboarding.status_changed` |

- `SourceEventId` is the producer's outbox message id. Producers without one (password change, saved searches, onboarding) build it with `ToDeterministicGuid`, so a retry is a duplicate.
- Requests carry ids, codes and the type's allowed variables only, never an event payload or a free-text reason. Send every variable the in-app wording uses: a missing one renders as empty text.
- Interest still calls `INotificationDispatcher` until INT-44. After that only `ChallengeDelivery` and `InvitationIssuer` (one-time secrets) may; `NotificationDispatcherUsageTests` fails on any other direct use.

## Templates and safe rendering (NTF-02)

- `NotificationTemplate` is one version of (TemplateCode, Channel, Locale): Draft -> Published -> Retired (`TemplateLifecycle`). Only one Published version per (code, channel, locale) (filtered unique index); a Published template never changes (`notification.template_immutable`), so new wording is a new version.
- `AddNotificationTemplates` seeds version 1, en-IN, Published, for InApp, Email, Sms and Push of every catalogue type from `NotificationWordingCatalogue`. Push, Sms and Email use the general wording with no placeholders (lock-screen safe); InApp may use the type's variables, such as `{{displayName}}`.
- `NotificationComposer` picks the Published template for each channel (`TemplateSelector`: recipient locale, then `Notification:DefaultLocale` en-IN) and renders it with `TemplateRenderer`: `{{name}}` placeholders only (`PlaceholderParser`), every request variable and placeholder must be in the template's allowed variables (`notification.unknown_variable` rejects the request), values HTML-encoded for Email and plain elsewhere (`ChannelEncoder`), Email bodies sanitized (`HtmlBodySanitizer`), Sms cut at 160 and Push at 120 characters.
- The notification stores the rendered InApp title and body with `TemplateCode` and `TemplateVersion`; each queued external delivery stores its rendered subject and body. Without a Published InApp template the catalogue wording is used (no version); without one for an external channel that delivery is `Failed` with `notification.template_not_published`.

## Delivery worker, retries and retention (NTF-08)

- `NotificationDeliveryWorker` runs when intake queues an external delivery and every minute (`NotificationSchedule`). It lists notifications with due deliveries (Queued, `NextAttemptOn` reached, no live lease), then one notification at a time: leases the due deliveries for 2 minutes (`DeliveryLeaseClaimer`; the row version makes a second pod's claim fail, so each delivery is attempted once per lease), sends each through `INotificationDispatcher` (`DeliverySender`; recipient = user id, values = notification number, rendered subject and body) and records the receipt (`DeliveryAttemptRecorder`). Each notification runs in its own service scope, so preferences and consent are read fresh, and one that fails is logged and does not stop the others. A result is recorded only while the delivery still holds the lease it was sent under. A provider that has not answered after `SendTimeoutSeconds` counts as a transient failure.
- An accepted receipt makes the delivery `Submitted` (never `Delivered` until provider receipts exist). A `Permanent` failure is `Failed` at once. A `Transient` failure (or an exception) stays `Queued` with `NextAttemptOn = now + random(0, min(30 s x 2^(attempt-1), 1 h))` (`RetrySchedule`, full jitter, `IJitterSource`); after 6 attempts it is `Failed` with `max_attempts` (dead letter). Every final failure writes `NotificationDeliveryFailed` to the outbox (`notification.delivery_failed.v1` on the bus).
- The notification status follows its deliveries (`NotificationLifecycle`): `Processing` while attempts run, then `Sent`, `PartiallySent` or `Failed`.
- `NotificationRetentionJob` (daily 03:00 UTC) deletes notifications and their deliveries 90 days after their last occurrence (a merged group counts from its newest alert), inbox entries and published outbox messages after 30 days.
- The worker logs notification number, channel, attempt, status and failure code only.

## Preferences and consent (NTF-03)

- `NotificationPreference` holds one choice per member, category and channel; anything not chosen uses the defaults in `PreferenceRules`. Security is locked on every channel except WhatsApp, and transactional in-app items cannot be turned off.
- Marketing outside the app also needs the member's consent (`ConsentGate` over `IConsentReader`). `DeliveryGate` checks preference and consent at intake and again before every send.
- An item whose category is off in the app is stored with `IsInApp` false and never appears in the centre or the unread count.

## Quiet hours (NTF-10)

- `NotificationRecipientSetting` keeps start, end and an IANA time zone. `QuietHoursWindow` finds the next allowed moment, including windows over midnight and daylight-saving changes.
- Push, SMS and WhatsApp deliveries of Service and Marketing alerts that fall in the window wait (`NextAttemptOn`); they are never dropped. Security, transactional and urgent alerts, email and in-app items are not held back (`QuietHoursRules`).

## Grouping and caps (NTF-18)

- Types with `NotificationGroupPolicy.MergeUnread` merge into the open unread item for the same group key (`GroupCount`, `LastOccurredOn`), with grouped wording. A filtered unique index allows one open group; a race is retried (`ConcurrencyRetry`).
- `ExternalSendCap` limits external alerts per type and time window. Over the cap the item still appears in the app.

## Notification centre and bell (NTF-07)

- `NotificationCentreService` reads and changes only the caller's items; another member's id is `notification.not_found`. Lists are newest first by last occurrence, with an opaque cursor (`NotificationCursor`).
- After the outbox publishes to the bus, `NotificationRealtimeRelay` sends `notification.created` or `notification.unread_changed` to the member through `IRealtimePublisher`: ids and counts only. If that fails, the portal still catches up by polling every minute.
- Public Portal: the bell in `PortalShell`, `/notifications` and `/notifications/preferences`.

One-time secrets (`identity.otp`, `identity.contact_verification`, `identity.password_reset`, `tenant.invitation`) are not in the catalogue and never enter the brick.

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Notification.Domain` | `Entities/` (`UserNotification`, `NotificationDelivery`, `NotificationInboxEntry`, `NotificationOutboxMessage`, `NotificationTemplate`, `NotificationPreference`, `NotificationRecipientSetting`), `Enums/`, `Repositories/`, `Rules/` (`NotificationTypeCatalogue`, `NotificationDeepLinkRules`, `NotificationRequestRules`, `NotificationLifecycle`, `DeliveryChannelRules`, `NotificationWordingCatalogue`, `TemplateLifecycle`, `TemplateRenderer`, `NotificationComposer`, `RetrySchedule`, `DeliveryAttemptRules`, `PreferenceRules`, `QuietHoursWindow`, `ExternalSendCap`, `NotificationCursor`) | SharedKernel |
| `Matrimony.Notification.Models` | `ValueObjects/NotificationStatistics` | none |
| `Matrimony.Notification.DTOs` | `Requests/`, `Responses/` (centre, preferences, statistics) | none |
| `Matrimony.Notification.BusinessLogicServices` | `Interfaces/`, `Services/` (publisher, handler, outbox dispatcher, delivery worker, retention job, schedule, statistics), `Helpers/` (intake and delivery steps), `Mappers/`, `Options/` | Domain, Models, DTOs, Integrations.Abstractions |
| `Matrimony.Notification.Infrastructure` | `Persistence/NotificationDbContext` (schema `notification`), `Configurations/`, `Migrations/`, `Repositories/` | Domain, DataLayer |
| `Matrimony.Notification.Api` | `Controllers/` (`NotificationController`, `NotificationCentreController`, `NotificationPreferencesController`) | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Notification.Mcp` | `Tools/NotificationTools` | BusinessLogicServices, DTOs, Infrastructure |

## Configuration

| Key | Default | Meaning |
|-----|---------|---------|
| `Notification:Channels:Enabled` | `InApp`, `Email`, `Sms` | External channels the brick may queue. Push stays off until device registration exists. |
| `Notification:Retry:BaseDelaySeconds`, `MaxDelaySeconds`, `MaxAttempts`, `LeaseSeconds`, `SendTimeoutSeconds` | 30, 3600, 6, 120, 20 | Retry backoff, lease and the wait for one provider answer. Keep the timeout times the number of external channels below the lease. |
| `Notification:Retention:Days`, `InboxDays` | 90, 30 | Retention of notifications and of inbox entries. |
| `Notification:DefaultLocale` | `en-IN` | Template locale used when the recipient's locale has no Published template. |

## REST endpoints

| Method | Route | Policy | Service method |
|--------|-------|--------|----------------|
| GET | `/api/notifications/statistics` | Staff | `INotificationStatisticsService.CalculateStatisticsAsync` |
| GET | `/api/notifications/mine?category=&before=&limit=` | SignedIn | `INotificationCentreService.ListMineAsync` |
| GET | `/api/notifications/mine/unread-count` | SignedIn | `CountUnreadAsync` |
| GET | `/api/notifications/{id}` | SignedIn | `FindMineAsync` |
| POST | `/api/notifications/{id}/read`, `/{id}/dismiss` | SignedIn | `MarkReadAsync`, `DismissAsync` |
| POST | `/api/notifications/read-all` (`upTo`, `category`) | SignedIn | `MarkAllReadAsync` |
| GET, PUT | `/api/notifications/preferences` | SignedIn | `INotificationPreferenceService.ReadMineAsync`, `UpdateMineAsync` |

The scaffold `GET /api/notifications`, `GET /api/notifications/{id}` and `POST /api/notifications` were removed in NTF-01.

## MCP tools

| Tool | Read-only | Service method |
|------|-----------|----------------|
| `notification_calculate_statistics` | Yes | `CalculateStatisticsAsync` |
| `notification_list_mine` | Yes | `ListMineAsync` |

## Tests

`tests/Matrimony.Notification.Tests`: intake (channels, duplicates, rejections, payload limit, templates), type and wording catalogues, deep-link rules, aggregate status, template lifecycle and selection, the renderer (allowlist, HTML encoding, sanitizer, Sms and Push limits), the retry schedule, leases, attempt outcomes the delivery worker (transient retries, permanent failure, dead letter), preferences and consent, quiet hours, grouping and caps, the notification centre (recipient only, cursor, read-all) and the realtime relay. `Architecture/` holds the dispatcher allowlist test and the producer tests, which check each request against `NotificationRequestRules`.
