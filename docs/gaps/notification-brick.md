# Notification brick: gaps

This file compares "18. Notification" ([docs/specs/18-notification.md](../specs/18-notification.md), stories NTF-01 to NTF-14, acceptance criteria NTF-001 to NTF-020) and the brick's `REQUIREMENTS.md` (US-18-01..03, FR-18-01..05, BR-18-01..02) with the code in `src/Bricks/18.Notification` and the notification sockets in `src/BuildingBlocks/Matrimony.Integrations*`.

Overall coverage: about 60% of the stories after cycle 2 wave 3. Built: intake with de-duplication, templates, preferences, quiet hours, grouping and caps, the retry worker, and the member notification centre. Missing: real providers, provider callbacks, suppression lists, admin screens, tenant templates and replay. Chat, Identity (password changed), Member, Profile, Search, Shortlist and Onboarding publish through `INotificationRequestPublisher`; Interest follows with INT-44.

Last reviewed: 2026-12-24 for the rows about NTF-01, 02, 03, 07, 08, 10, 17 and 18. Other rows, "Risky contradictions" and "Gaps" are the 2026-12-05 review; the "Cycle 2" table shows what replaced them.

## Decisions taken

| # | Decision | What the code does (or will do) |
|---|----------|---------------------------------|
| 1 | Stack | The spec targets .NET 8 and PostgreSQL. The brick uses .NET 10, EF Core 10 and SQL Server, schema `notification` (`NotificationDbContext.SchemaName`). |
| 2 | Routes | The spec uses `/api/v1/notifications`. The project has no versioned routes, so the brick uses `/api/notifications/...` (`NotificationEndpoints`); admin routes will live under `/api/notifications/admin/...` and provider webhooks under `/api/notifications/webhooks/{provider}`. |
| 3 | Error codes | Codes will follow the project's `notification.<reason>` style through `BusinessRuleException` (e.g. `notification.template_not_published`, `notification.unknown_variable`) instead of upper-case names. None exist yet. |
| 4 | Providers | Every vendor (email, SMS, WhatsApp, push) sits behind `INotificationChannel` in `Matrimony.Integrations.Abstractions`; the brick never references a vendor SDK. The spec's `NotificationProvider.CredentialReference` maps to environment variables or secret storage, never `appsettings*.json`. |
| 5 | Frontend | The spec describes a React web member centre and admin screens. The project builds them as Expo screens in the Public, Data Entry and Metadata portals through `@matrimony/api-client`. |
| 6 | Retry worker | The spec's queue and worker map to `IBackgroundJobScheduler` (in-process adapter now, Hangfire later), not a separate message broker. |

## What exists today

| Area | Status | Evidence |
|------|--------|----------|
| Brick projects and registration | Done (scaffold) | 7 projects; `NotificationApiRegistration`, `NotificationMcpRegistration`; mapped in `src/Host/Matrimony.Api/Composition/BrickEndpointMapping.cs` and the MCP host composition. |
| Persistence | Partial | `UserNotifications`, `NotificationDeliveries`, `NotificationInboxEntries`, `NotificationTemplates`, `NotificationPreferences`, `NotificationRecipientSettings` and the outbox. No provider, suppression, digest or audit tables. |
| REST endpoints | Partial | `NotificationCentreController` and `NotificationPreferencesController` (caller only), `NotificationController` (statistics, Staff). No admin or webhook routes. |
| MCP tools | Partial | `notification_list_mine`, `notification_calculate_statistics`. |
| Channel socket | Partial | `Integrations.Abstractions/Notifications/INotificationChannel.cs`, `INotificationDispatcher.cs`, `NotificationChannelKind` (Email, Sms, WhatsApp, Push, InApp), `NotificationMessage` (channel, recipient, template code, values), `NotificationReceipt` (provider, provider message id, accepted). |
| OTP socket | Partial | `IOtpDelivery` → `Integrations/Notifications/SmsOtpDelivery.cs` → dispatcher → SMS channel. |
| Development adapter | Partial | `Integrations/Notifications/LoggingNotificationChannel.cs`, one instance per channel kind (`IntegrationRegistration.AddNotificationSockets`), `Integrations:Notifications = Log`. No real provider. |
| Template codes | Partial | `NotificationTemplateCodes` lists 27 codes (identity, profile, interest, member, onboarding, search, shortlist). They are constants only: no template text, versions, locales or variable schema. |
| Producers | Built, except Interest (INT-44) | Identity (`PasswordChangedNotice`), Member (`MemberNotificationSubscriber`), Profile (`ProfileNotificationSubscriber`, `PhotoAccessNotificationSubscriber`), Search (`SavedSearchAlertRunner`), Shortlist (`ShortlistNotificationSubscriber`), Chat (`ChatNotificationSubscriber`) and Onboarding (`OnboardingNotifier`) call `INotificationRequestPublisher`. Only `ChallengeDelivery` and `InvitationIssuer` (one-time secrets) still call `INotificationDispatcher`; `NotificationDispatcherUsageTests` keeps that list closed. |
| Source-side retries | Partial (outside the brick) | Producer bricks run their own outboxes (e.g. `Shortlist.Domain/Entities/ShortlistOutboxMessage.cs` with `AttemptCount` and `MaximumAttempts`, `ShortlistOutboxDispatcher`), so a failed dispatch is retried by the source, not by Notification. No backoff, jitter or permanent/transient split. |
| Unit tests | Partial | `tests/Matrimony.Notification.Tests` covers intake, templates, preferences, quiet hours, grouping, the delivery worker, the centre and the realtime relay. |
| Portal screens | Partial | Public Portal bell, `/notifications` and `/notifications/preferences`. No Data Entry or Metadata Portal screens. |
| Permissions | Missing | No `NOTIFICATION.*` codes in the Identity catalogue. |

## Spec coverage

### Entities (18.2)

| Entity | Status | Notes |
|--------|--------|-------|
| Notification | Built | `UserNotification`. |
| NotificationDelivery | Built |  |
| NotificationTemplate | Built | Seeded en-IN templates; no admin API. |
| NotificationPreference | Built | With `NotificationRecipientSetting` for quiet hours and time zone. `MemberUser.CanReceiveNotifications` is still not read. |
| NotificationProvider | Missing | Provider is a single config value (`IntegrationOptions.Notifications`); no health, rate limit or config version. |
| NotificationSuppression | Missing | No opt-out, bounce or complaint list. |
| NotificationEventInbox | Built | `NotificationInboxEntry`. |
| NotificationDigest | Missing | |
| NotificationAudit | Missing | |

### Delivery pipeline (18.3)

| Step | Status | Notes |
|------|--------|-------|
| 1 Receive versioned event or command | Built | `NotificationRequest` through `INotificationRequestPublisher`, sent as `notification.requested.v1`. |
| 2 Validate schema/authenticity | Missing | |
| 3 Deduplicate event | Built | Inbox identity (source module, event id, recipient, type). |
| 4 Resolve recipient and allowed type | Partial | Producers send a recipient user id and a catalogue type. The user id is not yet resolved to an email or phone (`IRecipientContactReader`). |
| 5 Consent, preference, suppression, quiet hours, safety | Partial | Preferences, marketing consent and quiet hours are checked at intake and before each send; no suppression list or block check. |
| 6 Select published template and locale | Built |  |
| 7 Render allowlisted variables safely | Built |  |
| 8 Create notification and delivery records | Built |  |
| 9 Enqueue | Built | `NotificationDeliveryWorker`. |
| 10 Provider adapter sends | Partial | `LoggingNotificationChannel` only. |
| 11 Authenticated provider receipt | Missing | |
| 12 Bounded retry with backoff and jitter | Built |  |
| 13 Stop on permanent failure | Built |  |
| 14 Status and metrics | Missing | |

### Template and channel rules (18.4)

| Rule | Status |
|------|--------|
| Schema-defined, allowlisted variables; no template injection; sanitized HTML email | Missing |
| Tenant customizes only approved content; mandatory security wording locked | Missing |
| Preview / test send behind permission | Missing |
| No private notes, sensitive fields, documents or credentials in content | Built: requests carry ids, codes and allowed variables only; event payloads and reasons are never passed on |
| Marketing needs consent and opt-out; suppression checked just before send | Partial: consent and opt-out are checked just before send; no suppression list |
| Quiet hours in recipient time zone | Built |
| Transactional/security categories platform-defined (BR-18-02) | Built |
| Deep links re-check authorization | Built: the target screen authorizes itself |
| Authenticated, deduplicated provider callbacks | Missing |
| Dead-letter queue and safe replay | Missing |
| Provider acceptance not treated as read | Partial: `NotificationReceipt.IsAccepted` only means accepted, but there is no read state at all. |

### APIs (18.5)

| Spec route | Status | Notes |
|------------|--------|-------|
| `GET /mine`, `GET /{id}` | Built | Recipient only. |
| `POST /{id}/read`, `POST /read-all`, `POST /{id}/dismiss` | Built |  |
| `GET/PUT /preferences` | Built |  |
| Admin templates (list, create, draft, publish, preview) | Missing | |
| `GET /admin/deliveries`, `GET/PUT /admin/providers/{id}` | Missing | |
| `GET/POST /admin/suppressions` | Missing | |
| `GET /admin/failed`, `POST /admin/failed/{id}/retry` | Missing | |
| `GET /admin/audit` | Missing | |
| `POST /webhooks/{provider}` with signature check | Missing | |
| Scaffold `POST /api/notifications`, `GET /statistics` | Removed / Staff only | The scaffold create route is gone; statistics is staff-only. |

### Frontend and permissions (18.6)

| Item | Status |
|------|--------|
| Member centre: unread count, category filters, read/dismiss, deep links, empty/loading/error states (Public Portal) | Built |
| Member notification preferences screen | Built |
| Staff notifications in the Data Entry Portal | Missing |
| Admin: template editor, variable validation, locale preview, delivery monitoring, provider health, failed queue, suppression, audit (Metadata Portal) | Missing |
| api-client `notificationsApi`, query keys, types | Built |
| 13 `NOTIFICATION.*` permissions seeded in Identity and used on endpoints | Missing |

### Acceptance criteria (18.7)

| ID | Criterion | Status |
|----|-----------|--------|
| NTF-001 | Duplicate source event creates no duplicate notification | Built |
| NTF-002 | Unpublished template not used | Built |
| NTF-003 | Unknown template variable rejected | Built |
| NTF-004 | HTML rendered safely | Built |
| NTF-005 | Channel/category preference applied | Built |
| NTF-006 | Marketing suppression checked just before send | Partial (consent and opt-out just before send; no suppression list) |
| NTF-007 | Quiet hours use recipient time zone | Built |
| NTF-008 | Permanent failure not retried | Built |
| NTF-009 | Transient retries bounded | Built |
| NTF-010 | Provider callback authenticated and deduplicated | Missing |
| NTF-011 | Submitted and delivered distinguished | Missing |
| NTF-012 | Provider outage does not lose intent | Partial (source outboxes keep the event until `MaximumAttempts`; OTP sends and the password-changed notice have no outbox) |
| NTF-013 | Replay creates no duplicate | Missing |
| NTF-014 | Sensitive payload excluded from logs | Violated (see contradiction 1) |
| NTF-015 | Tenant cannot alter mandatory security content | Missing |
| NTF-016 | Only recipient reads notification | Built |
| NTF-017 | Deep link reauthorizes | Built |
| NTF-018 | Opt-out suppresses marketing | Built |
| NTF-019 | Secrets use vault reference | Partial (no secrets exist yet; project rule keeps them out of appsettings) |
| NTF-020 | Dead-letter and monitoring exist | Missing |

### Stories (18.7)

| Story | Title | Status |
|-------|-------|--------|
| NTF-01 | Schema / inbox | Built |
| NTF-02 | Templates / versioning | Built (minimal: seeded templates) |
| NTF-03 | Preferences | Built |
| NTF-04 | Email adapter | Partial (logging adapter behind the socket) |
| NTF-05 | SMS adapter | Partial (logging adapter; `SmsOtpDelivery`) |
| NTF-06 | Push adapter | Partial (logging adapter) |
| NTF-07 | In-app centre | Built |
| NTF-08 | Retry worker | Built |
| NTF-09 | Callbacks | Missing |
| NTF-10 | Suppression / quiet hours | Partial (quiet hours built; suppression lists later) |
| NTF-11 | Tenant templates | Missing |
| NTF-12 | Admin monitoring | Missing |
| NTF-13 | Dead-letter / replay | Missing |
| NTF-14 | Security / consent / load tests | Missing |

Brick `REQUIREMENTS.md`: US-18-01 (notified on interest received/answered) is Partial (Interest dispatches `interest.*` to `InApp`, which only logs); US-18-02, US-18-03, FR-18-02..05 and BR-18-01..02 are Missing; FR-18-01 is Partial (all five channel kinds exist as logging adapters). Journey story JP7-04 is Planned.

## Risky contradictions in current code

1. **OTP codes and event payloads are written to logs (NTF-014).** `LoggingNotificationChannel` logs `{@Values}`; `SmsOtpDelivery` and `ChallengeDelivery` put the OTP and reset `code` in `Values`, and `MemberNotificationSubscriber` / `ProfileNotificationSubscriber` pass the whole event `payload` as a value. In any environment running the `Log` provider, sign-in and reset codes are in the application log.
2. **"In-app" notifications are lost.** Seven producers send on `NotificationChannelKind.InApp`, and the UI tells members "You get an in-app notification" (`apps/public-portal/src/components/shortlists/UpcomingReminders.tsx`), but the InApp channel only logs; there is nothing to read. Shortlist and Search treat `IsAccepted = true` as success, so their outboxes mark the event published.
3. **Anonymous endpoints (NTF-016).** `NotificationEndpoints` has no `RequireAuthorization` and the host has no fallback policy, so anyone can list, read and create notification records. Harmless while records are empty, unsafe as soon as real content lands.
4. **Producers decide delivery.** Every brick picks channel, recipient string and values itself and calls the vendor socket directly, so preferences, suppression, quiet hours, templates and deduplication can't be enforced in one place, and baseline rule B10 is inverted (the source module, not Notification, owns delivery). The fix needs a SharedKernel contract and a migration of every producer.
5. **Synchronous identity sends have no outbox.** OTP and password-changed notices are dispatched inline; a provider outage fails the request and leaves no retryable intent (NTF-012).

## Gaps

### P0: needed before members can see notifications safely

| Gap | Stories / acceptance |
|-----|----------------------|
| Stop logging values: log template code, channel and a masked recipient only. | NTF-014 (shared file `LoggingNotificationChannel`, additive minimal change) |
| Replace `NotificationMessage` with the spec's `Notification` and `NotificationDelivery` entities (recipient user id, tenant, type, category, priority, source module/event id, template code/version, minimal payload, status, idempotency key unique), migration with backfill/drop of the empty placeholder table. | NTF-01, NTF-001 |
| `NotificationEventInbox` with a unique `(SourceModule, SourceEventId)` and an idempotent intake service. | NTF-01, NTF-001, NTF-013 |
| SharedKernel contract for producers (e.g. `INotificationRequestPublisher` with a versioned `NotificationRequest`: source module, source event id, recipient user id, type, category, minimal variables) implemented by the brick; an InApp channel that stores into the brick instead of logging. | NTF-01, NTF-07, US-18-01 |
| Secure member endpoints: `GET /api/notifications/mine` (paged, category filter, unread count), `GET /{id}`, `POST /{id}/read`, `POST /read-all`, `POST /{id}/dismiss`, recipient-only, signed-in; remove or restrict the scaffold `POST /` and `GET /statistics`. | NTF-07, NTF-016 |
| Seed the 13 `NOTIFICATION.*` permissions in Identity's catalogue (Identity brick change) and protect admin endpoints with them. | 18.6 |
| Public Portal notification centre (bell with unread count, list, read/dismiss, empty/loading/error states) and api-client `notificationsApi`, `notificationKeys`, types. | NTF-07 |
| Delivery worker on `IBackgroundJobScheduler`: queued deliveries, bounded exponential backoff with jitter, permanent vs transient failure (`NotificationReceipt` needs a failure code and permanence flag: additive socket change), dead-letter state. | NTF-08, NTF-008, NTF-009, NTF-012, NTF-020 |
| Unit tests (`tests/Matrimony.Notification.Tests`) for status transitions, dedup, retry schedule and recipient-only access. | NTF-14 |

### P1: member control and template safety

| Gap | Stories / acceptance |
|-----|----------------------|
| `NotificationPreference` per user, channel and category with quiet hours and IANA time zone; `GET/PUT /api/notifications/preferences`; transactional and security categories always on (BR-18-02). Public Portal preferences screen. | NTF-03, NTF-005, NTF-007, US-18-02, BR-18-01, BR-18-02 |
| `NotificationSuppression` (opt-out, bounce, complaint) checked immediately before send; marketing requires consent through `IMemberConsentReader`. | NTF-10, NTF-006, NTF-018 |
| `NotificationTemplate` per code, channel and locale with Draft/Published/Retired, immutable published versions, allowlisted variable schema, safe renderer with HTML escaping/sanitizing; seed templates for the 27 existing `NotificationTemplateCodes`. | NTF-02, NTF-002, NTF-003, NTF-004, US-18-03 |
| Admin template API (list, create, draft, publish, preview) and Metadata Portal template editor with variable validation and locale preview. | NTF-02, NTF-12 |
| Migrate every producer (Identity, Member, Profile, Interest, Shortlist, Search, Onboarding system) from `INotificationDispatcher` to the new contract; each change belongs to the owning brick's agent. Member and Profile must stop sending the whole event payload. | NTF-01, NTF-014 |
| Recipient resolution contract (user id to email/phone/locale/time zone), implemented by Identity, so producers stop passing raw contacts. | 18.3 step 4 |
| Deep links that point at a route and are re-authorized by the owning brick when opened. | NTF-017 |
| Outbox events `NotificationCreated`, `NotificationSubmitted`, `NotificationDelivered`, `NotificationFailed`, `NotificationSuppressed` in the same save. | Baseline event catalogue |

### P2: providers, operations and tenants

| Gap | Stories / acceptance |
|-----|----------------------|
| Real email, SMS, WhatsApp and push adapters in their own `Matrimony.Integrations.<Vendor>` projects, keys from secret storage only. Providers are still an open question in `REQUIREMENTS.md`. | NTF-04, NTF-05, NTF-06, NTF-019 |
| `POST /api/notifications/webhooks/{provider}` with signature verification and receipt dedup; Submitted vs Delivered statuses. | NTF-09, NTF-010, NTF-011 |
| `NotificationProvider` registry (health, rate limit, config version, credential reference) and `GET/PUT /admin/providers/{id}`. | NTF-12, NTF-019 |
| Admin monitoring: deliveries, failed queue with retry, suppressions, audit (`NotificationAudit`), Metadata Portal screens; safe replay from dead-letter without duplicates. | NTF-12, NTF-13, NTF-013, NTF-020 |
| Tenant templates that can change only approved content and never mandatory security wording; waits for tenant resolution (JP7-06). | NTF-11, NTF-015 |
| `NotificationDigest` (daily/weekly bundling, e.g. for `search.new_matches`). | 18.2 |
| Staff notifications in the Data Entry Portal. | REQUIREMENTS portal usage |
| Security, consent, integration and load tests. | NTF-14 |

## Suggested implementation order

1. Mask values in `LoggingNotificationChannel` (one-line additive fix; removes the OTP-in-logs risk now).
2. NTF-01: `Notification`, `NotificationDelivery`, `NotificationEventInbox` entities, configurations and migration; intake service with idempotency; SharedKernel producer contract; storing InApp channel; unit tests.
3. NTF-07: recipient-only member endpoints, `NOTIFICATION.*` permissions (with Identity), api-client and Public Portal notification centre.
4. NTF-08 and NTF-13: delivery worker with backoff, permanent failures and dead-letter; extend `NotificationReceipt` additively.
5. NTF-02: templates with versions, variable schema and safe rendering; seed the existing template codes; admin template API and Metadata Portal editor.
6. NTF-03 and NTF-10: preferences, quiet hours, suppression and consent checks; Public Portal preferences screen.
7. Done in NTF-17 for every producer except Interest (INT-44).
8. NTF-04..06, NTF-09: real provider adapters and authenticated webhooks once providers are chosen.
9. NTF-11, NTF-12, NTF-14: tenant templates, admin monitoring screens, security and load tests.

## Cycle 2

Planned 2026-12-14 in [cycle-2.md](../process/cycles/cycle-2.md); stories in `jira/plan/backlog/14-notification.json`. Status here changes to Done when each story is verified in step 6.

| Gap (this file) | Story | Cycle 2 scope | Status |
|-----------------|-------|---------------|--------|
| P0 stop logging values; contradiction 1 | NTF-15 | Masked logging channel; `NotificationReceipt.FailureKind` and `FailureCode` | Done, verified 2026-12-24 |
| P0 entities, inbox, producer contract; contradictions 3 and 4 (scaffold routes, producers decide delivery) | NTF-01 | `UserNotification`, `NotificationDelivery`, `NotificationInboxEntry`, `NotificationOutboxMessage`; `INotificationRequestPublisher` over the event bus socket; scaffold routes removed | Done, verified 2026-12-24 (migration `AddNotificationCore`) |
| P1 templates | NTF-02 | Minimal: seeded en-IN published templates, allowlisted variables, safe rendering; admin API and editor later | Done, verified 2026-12-24 (migration `AddNotificationTemplates`) |
| P0 delivery worker; contradiction 5 (no retryable intent) for every producer except the secret senders | NTF-08 | Lease-based worker, full-jitter backoff, transient vs permanent, dead-letter state, 90-day retention | Done, verified 2026-12-24 (migration `AddNotificationDeliveryRetry`) |
| P1 preferences and consent | NTF-03 | Category x channel preferences, Security and Transactional locks, marketing consent through `IConsentReader` (no suppression lists) | Done, verified 2026-12-24 (migration `AddNotificationPreferences`) |
| P1 quiet hours | NTF-10 | Quiet hours in the member's IANA time zone, defer not drop | Done, verified 2026-12-24 (columns in `AddNotificationPreferences`) |
| P0 member endpoints, api-client, centre; contradiction 2 (in-app lost) | NTF-07 | Recipient-only routes, bell with live unread count, `/notifications` screen | Done, verified 2026-12-24 (no migration) |
| Alert spam (market CY2-7) | NTF-18 | Grouping by key and hourly external caps | Done, verified 2026-12-24 (migration `AddNotificationGrouping`) |
| P1 migrate every producer | NTF-17 | Identity (password changed), Member, Profile (two subscribers), Search, Shortlist, Onboarding; Interest in INT-44 and Chat in CHAT-11 | Done, verified 2026-12-24 (no migration) |

Decisions added in cycle 2:

- Secret-bearing messages (`identity.otp`, `identity.contact_verification`, `identity.password_reset`, `tenant.invitation`) never enter the brick and stay on the direct secret path, so contradiction 5 remains for them by design; the user's Resend action is their retry.
- Decision 6 above ("not a separate message broker") is superseded: the brick consumes `notification.requested.v1` from the event bus socket (`IEventBus`, in-process now, broker later, owner request R-38); delivery retries still run on `IBackgroundJobScheduler`.
- Member routes use `SignedIn` and recipient filtering; the 13 `NOTIFICATION.*` permissions are seeded with the admin routes later.
- NTF-01: a notification whose deliveries are all in-app is `Sent` as soon as it is stored; one with a queued external delivery stays `Pending` until the delivery worker runs.
- NTF-01: the bus event id of `notification.requested.v1` is a deterministic GUID over (SourceModule, SourceEventId, RecipientUserId, TypeCode), so a producer retry carries the same id. The inbox entry keeps `EventId`, `DuplicateCount` and `LastDuplicateOn`; a duplicate that loses a race at save (unique index) is acknowledged without an error.
- NTF-01: the stored `PayloadJson` is the request's variables only (ids, codes and short display values). `AddNotificationCore` refuses to drop `NotificationMessages` if it has rows. The scaffold MCP tools `notification_list`, `notification_find` and `notification_create` went with the scaffold routes.
- NTF-01: `BusNotificationRequestPublisher` and `NotificationOutboxDispatcher` need an `IEventBus` registration (BL-20-05, `InProcessEventBus`), so the integration-architect branch merges before this one (cycle-2 merge order).
- NTF-02: templates are platform-wide (no `TenantId` column yet; tenant overrides come with NTF-11). The seed is generated from `NotificationWordingCatalogue` with deterministic ids, so changing seeded wording means a new template version, not an edit. Templates are read per intake without the 5-minute `ICacheStore` cache the story suggests (one indexed query per request; added when load needs it).
- NTF-02: a template's allowed variables are the type's variables on every channel; lock-screen safety comes from the Push, Sms and Email wording having no placeholders (unit-tested), so a request carrying `displayName` is still valid for those channels.
- NTF-08: every entity already has the shared `RowVersion` concurrency column (DataLayer convention), so `AddNotificationDeliveryRetry` adds only `NextAttemptOn`, `LeaseExpiresOn` and `FailureKind` (existing rows get `None`) plus the (Status, NextAttemptOn) index. A lost lease or a concurrent save surfaces as `notification.concurrent_change` inside the worker and the notification is skipped; an attempt whose result could not be saved is sent again after the lease expires (at least once). A receipt with `IsAccepted = false` and no `FailureKind` (older adapters) counts as Transient, as does an exception from the dispatcher (`provider_unavailable`).
- NTF-08: external deliveries are sent with the recipient's user id as the address (D8) and the rendered subject and body as values; real providers need `IRecipientContactReader` first. The in-process scheduler runs the sweep at minute granularity, so a retry delay under a minute waits for the next sweep. Retention also deletes published outbox messages after 30 days.
- NTF-03: defaults the story leaves open: Transactional Email and Push are on and Sms is off (the catalogue already emails those types); Security is locked on for every channel except WhatsApp; WhatsApp is off everywhere. `isOnByDefault` is returned so the portal can offer Reset to defaults.
- NTF-03: the type catalogue stays in charge of reach. A member can turn a named channel off, and turning on a channel that is off by default (for example Service on Email) adds it only to types that already name an external channel, so in-app-only types never start sending.
- NTF-03: a member may turn Service or Marketing off in the app. The notification is still stored (for de-duplication, caps and support) but `UserNotification.IsInApp` is false, so it never shows in the centre or the unread count. `AddNotificationPreferences` adds the column and backfills it from the in-app deliveries.
- NTF-03: the channel preference is checked again right before each send, together with the consent, so a deferred or retried delivery respects a later change (`preference_off`, `consent_missing`).
- NTF-03: preferences are read from the database per intake and per send, without the 5-minute `ICacheStore` cache the story suggests: the per-pod memory cache could keep sending on a channel the member just turned off. `NotificationOutboxMessages.NotificationId` became nullable for user-level events such as `NotificationPreferencesChanged`.
- NTF-03: an unknown category is refused with the extra code `notification.invalid_category` (400).
- NTF-10: quiet hours are applied when a delivery is created and again right before each send, so a retry or a late worker run inside the window is deferred too. An omitted `quietHours` in the PUT leaves them unchanged. Saving the same start and end is refused even when quiet hours are switched off.
- NTF-10: Windows time zone names are refused (only IANA ids). The portal lists common zones plus the saved and device zones, and shows `Asia/Calcutta` (the old name browsers report) as `Asia/Kolkata`.
- NTF-18: only types with the `MergeUnread` policy keep a group key, and only while the member receives that type in the app. A filtered unique index (`IX_UserNotifications_OpenGroup`) allows one open group per recipient, type and key; two requests racing to open it end as one item, because intake retries `notification.concurrent_change` up to five times.
- NTF-18: a merge adds a delivery per external channel with the next `Occurrence`, so `NotificationDeliveries` is unique on (NotificationId, Channel, Occurrence). A push still waiting (for example during quiet hours) gets the grouped text instead of a second push.
- NTF-18: the cap counts alerts, not channels: one occurrence sent as push and email counts once. Waiting and accepted sends count; failed and suppressed ones do not. The cap resets exactly one window after the send.
- NTF-18: grouped wording is seeded as its own template codes (`<type>.grouped`), whose only variable is `groupCount`, so no name can appear in it.
- NTF-18: because a merge or a read can now change a notification while its push is being sent, the worker saves its result again on a conflict instead of leaving the lease to expire, which would have sent the push twice.
- NTF-07: lists and cursors are ordered by (`LastOccurredOn`, id), not by `CreatedOn` as the story says, because a merged alert moves back to the top. `read-all` compares `upTo` with the same column and never goes past the server's current time.
- NTF-07: `read`, `read-all` and `dismiss` return the new unread count, are idempotent, and write one `NotificationsRead` outbox message (`notification.read.v1`) only when something changed. A foreign id is `notification.not_found` (404); a dismissed one stays readable by its owner through `GET /{id}` and dismissing it again changes nothing.
- NTF-07: realtime hints (`notification.created`, `notification.unread_changed`) carry ids, type, category and counts, never text. A hint that fails is logged and does not hold back the outbox; portals poll every minute while the live connection is not connected.
- NTF-07: the portal opens only the deep links in `notificationRoutes.ts` (the same patterns as `NotificationTypeCatalogue`); anything else marks the item read and stays on the list. The target screen authorizes itself.
- NTF-07: hiding the Notifications tab in Portal UI also hides the bell and stops the polling. The Metadata Portal does not offer that tab yet (`managedPortals.ts`).
- NTF-07: unread changes are announced politely at most once per 10 seconds on web and Android; iOS has no live regions, so VoiceOver reads the count only when the bell is focused.
- NTF-07: no committed frontend test covers the item mapper, because the portals have no unit-test runner.
- NTF-17: a member's own link from self-registration (`MemberUserLinked` where the target is the member) sends nothing, because the security message "New manager linked" would be wrong. A removed manager or revoked person gets a link to `/memberships`, since they can no longer open the membership.
- NTF-17: `ProfilePublished` (the member republishes) now sends `profile.published`, like `ProfileApproved`; before, it sent nothing. Rejection reasons are free text, so `reasonCode` is left out and the member reads the reason on the profile.
- NTF-17: photo request alerts name nobody. The in-app templates start with `{{displayName}}` and an omitted variable renders as empty text, so the producer sends the neutral "A member". Real names need a lookup that respects the other member's privacy settings.
- NTF-17: the password-changed notice is requested after the credential save, ignores a dropped client connection, and a failure is logged instead of failing the saved change. It has no outbox, so a crash or outage at that moment loses the notice (NTF-012).
- NTF-17: the password-changed alert goes to InApp and Email for everyone (type catalogue). It used to go straight to the contact, by SMS for phone-only accounts. With a real email provider it needs `IRecipientContactReader` first, because deliveries are addressed by user id (D8).
- NTF-17: source event ids without an outbox: password change = user and time of change; saved search = search and local day (a rerun on the same day is a duplicate); onboarding = member, status and how many times the case entered it. A saved search whose alert fails stays due and no longer stops the other alerts.
- NTF-17: `OnboardingNotifier` lets a failed request fail the refresh, so the status change is not saved and the next refresh asks again.
- NTF-17: producer tests for Member, Profile, Shortlist and Onboarding live in `tests/Matrimony.Notification.Tests/Architecture` and check every request against the brick's own `NotificationRequestRules`, because intake stores a bad request as `Rejected` without telling the producer.

Open after NTF-17:

- When INT-44 is merged, delete `ProducerAwaitingInterestStory` from `NotificationDispatcherUsageTests`.
- The `interest.*` in-app templates also start with `{{displayName}}`, while INT-44 sends `interestId` only, which would show " is interested in your profile.". The brick should use the neutral wording when a personal variable is missing.
- `member.created` for a family-managed member goes to the dependent account, which has no login, so nobody reads it; the manager gets only `member.user_linked`.

Review of cycle 2 wave 2 (2026-12-24, NTF-03, 07, 08, 10, 18). Fixed: a worker whose lease was taken over could overwrite the other worker's accepted send and cause a third one; a provider timeout (`TaskCanceledException`) stopped the whole batch, and a send had no time limit; preferences were cached for a whole worker batch instead of read right before each send; retention deleted a group 90 days after its first alert even when it was merged yesterday; `read-all` loaded every unread row at once (now 200 per save); a `null` entry in the preferences PUT was a 500; an alert that arrived between the first page load and the first live connection was missed until the next one.

Open from that review:

| Severity | Finding | Where | Story |
|----------|---------|-------|-------|
| Medium | Reading a conversation does not mark its chat notification read, so the bell keeps counting messages the member has already seen, and it also rises while the thread is open. Chat should publish a "read up to" event that Notification uses to close the group `chat:{conversationId}`. | `ChatNotificationGate.cs`, `NotificationReadMarker.cs` | NTF-07, CHAT-11 |
| Medium | When a session ends by an expired or revoked refresh token (not by Sign out), the React Query cache is kept. On a shared device the next member can briefly see the previous member's cached notifications and chats. Affects every portal; clear the cache when the user id changes. | `packages/api-client/src/session/refreshSession.ts` | ID-09, NTF-07 |
| Low | A push held for quiet hours or a retry is still sent after the member has read the item in the app. Dropping it needs a rule for the group that opens afterwards, whose own push was capped because of the held one. | `DeliveryGate.cs` | NTF-10, NTF-18 |
| Low | A live connection stays open for up to 15 minutes (access token lifetime) after sign-out on another device, suspension or lockout. It receives ids and counts only. | `RealtimeHub.cs` | BL-20-08 |
| Low | Two alerts of one type for different groups that arrive at the same moment can both pass the external cap (count, then insert), so a member can get one alert more than the cap. | `DeliveryPlanner.cs` | NTF-18 |
| Low | Marketing push and in-app items need only the member's own opt-in, because no consent purpose exists for them (`needsConsent` is false). No marketing type exists yet; decide before the first one. | `ConsentRequirement.cs` | NTF-03 |
| Low | Reverting `AddNotificationGrouping` fails once a grouped notification has two deliveries on one channel (the old unique index cannot be created). Roll forward instead. | `20261224041413_AddNotificationGrouping.cs` | NTF-18 |
| Low | Two outbox runs at the same time publish the same events twice and one of them logs a failed job. Consumers are idempotent, so only the noise and duplicate live hints remain. The same pattern is in the other bricks. | `NotificationOutboxDispatcher.cs` | NTF-01, fixed 2026-12-24 for every brick with `OutboxDrainer` |

Still open after cycle 2 (later): suppression lists (opt-out, bounce, complaint), digests, provider webhooks and receipts (NTF-09), real provider adapters (NTF-04 to NTF-06), provider registry and admin monitoring (NTF-12), dead-letter replay (NTF-13), tenant templates (NTF-11), staff notifications in the Data Entry Portal, family copy, recipient contact resolution (`IRecipientContactReader`), device-token registration for push, `NOTIFICATION.*` permissions, `MemberDeletionRequested` clean-up, and security and load tests (NTF-14).
