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

## Templates and safe rendering (NTF-02)

- `NotificationTemplate` is one version of (TemplateCode, Channel, Locale): Draft -> Published -> Retired (`TemplateLifecycle`). Only one Published version per (code, channel, locale) (filtered unique index); a Published template never changes (`notification.template_immutable`), so new wording is a new version.
- `AddNotificationTemplates` seeds version 1, en-IN, Published, for InApp, Email, Sms and Push of every catalogue type from `NotificationWordingCatalogue`. Push, Sms and Email use the general wording with no placeholders (lock-screen safe); InApp may use the type's variables, such as `{{displayName}}`.
- `NotificationComposer` picks the Published template for each channel (`TemplateSelector`: recipient locale, then `Notification:DefaultLocale` en-IN) and renders it with `TemplateRenderer`: `{{name}}` placeholders only (`PlaceholderParser`), every request variable and placeholder must be in the template's allowed variables (`notification.unknown_variable` rejects the request), values HTML-encoded for Email and plain elsewhere (`ChannelEncoder`), Email bodies sanitized (`HtmlBodySanitizer`), Sms cut at 160 and Push at 120 characters.
- The notification stores the rendered InApp title and body with `TemplateCode` and `TemplateVersion`; each queued external delivery stores its rendered subject and body. Without a Published InApp template the catalogue wording is used (no version); without one for an external channel that delivery is `Failed` with `notification.template_not_published`.

One-time secrets (`identity.otp`, `identity.contact_verification`, `identity.password_reset`, `tenant.invitation`) are not in the catalogue and never enter the brick.

## Projects

| Project | Contains | References |
|---------|----------|------------|
| `Matrimony.Notification.Domain` | `Entities/` (`UserNotification`, `NotificationDelivery`, `NotificationInboxEntry`, `NotificationOutboxMessage`, `NotificationTemplate`), `Enums/`, `Repositories/`, `Rules/` (`NotificationTypeCatalogue`, `NotificationDeepLinkRules`, `NotificationRequestRules`, `NotificationLifecycle`, `DeliveryChannelRules`, `NotificationWordingCatalogue`, `TemplateLifecycle`, `TemplateRenderer`, `NotificationComposer`) | SharedKernel |
| `Matrimony.Notification.Models` | `ValueObjects/NotificationStatistics` | none |
| `Matrimony.Notification.DTOs` | `Responses/NotificationStatisticsResponse` | none |
| `Matrimony.Notification.BusinessLogicServices` | `Interfaces/`, `Services/` (publisher, handler, outbox dispatcher, schedule, statistics), `Helpers/` (intake steps), `Mappers/`, `Options/` | Domain, Models, DTOs, Integrations.Abstractions |
| `Matrimony.Notification.Infrastructure` | `Persistence/NotificationDbContext` (schema `notification`), `Configurations/`, `Migrations/`, `Repositories/` | Domain, DataLayer |
| `Matrimony.Notification.Api` | `Controllers/NotificationController` | BusinessLogicServices, DTOs, Infrastructure |
| `Matrimony.Notification.Mcp` | `Tools/NotificationTools` | BusinessLogicServices, DTOs, Infrastructure |

## Configuration

| Key | Default | Meaning |
|-----|---------|---------|
| `Notification:Channels:Enabled` | `InApp`, `Email`, `Sms` | External channels the brick may queue. Push stays off until device registration exists. |
| `Notification:DefaultLocale` | `en-IN` | Template locale used when the recipient's locale has no Published template. |

## REST endpoints

| Method | Route | Policy | Service method |
|--------|-------|--------|----------------|
| GET | `/api/notifications/statistics` | Staff | `INotificationStatisticsService.CalculateStatisticsAsync` |

The scaffold `GET /api/notifications`, `GET /api/notifications/{id}` and `POST /api/notifications` were removed in NTF-01. Member routes arrive with NTF-07.

## MCP tools

| Tool | Read-only | Service method |
|------|-----------|----------------|
| `notification_calculate_statistics` | Yes | `CalculateStatisticsAsync` |

## Tests

`tests/Matrimony.Notification.Tests`: intake (channels, duplicates, rejections, payload limit, templates), type and wording catalogues, deep-link rules, aggregate status, template lifecycle and selection, and the renderer (allowlist, HTML encoding, sanitizer, Sms and Push limits).
