# Notification brick: gaps

This file compares "18. Notification" ([docs/specs/18-notification.md](../specs/18-notification.md), stories NTF-01 to NTF-14, acceptance criteria NTF-001 to NTF-020) and the brick's `REQUIREMENTS.md` (US-18-01..03, FR-18-01..05, BR-18-01..02) with the code in `src/Bricks/18.Notification` and the notification sockets in `src/BuildingBlocks/Matrimony.Integrations*`.

Overall coverage: about 5%. The brick is still the generated scaffold; the only working part of notification delivery is the socket layer (`INotificationDispatcher` → `LoggingNotificationChannel`), which every other brick already calls directly and which only writes a log line. No in-app notification is stored anywhere, so a member can't see a single notification today.

Last reviewed: 2026-12-05.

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
| Persistence | Scaffold only | One table `notification.NotificationMessages` with only `Id`, audit fields and `Status` (`Pending`/`Active`/`Archived`), `Persistence/Migrations/20261130185630_InitialCreate.cs`. No recipient, type, template, channel, payload or idempotency key. |
| REST endpoints | Scaffold only | `Matrimony.Notification.Api/Endpoints/NotificationEndpoints.cs`: `GET /api/notifications`, `GET /{id}`, `POST /`, `GET /statistics`. No authorization, no caller filter. |
| MCP tools | Scaffold only | `Matrimony.Notification.Mcp/Tools/NotificationTools.cs`: `notification_list`, `notification_find`, `notification_create`, `notification_calculate_statistics` over the same empty records. |
| Channel socket | Partial | `Integrations.Abstractions/Notifications/INotificationChannel.cs`, `INotificationDispatcher.cs`, `NotificationChannelKind` (Email, Sms, WhatsApp, Push, InApp), `NotificationMessage` (channel, recipient, template code, values), `NotificationReceipt` (provider, provider message id, accepted). |
| OTP socket | Partial | `IOtpDelivery` → `Integrations/Notifications/SmsOtpDelivery.cs` → dispatcher → SMS channel. |
| Development adapter | Partial | `Integrations/Notifications/LoggingNotificationChannel.cs`, one instance per channel kind (`IntegrationRegistration.AddNotificationSockets`), `Integrations:Notifications = Log`. No real provider. |
| Template codes | Partial | `NotificationTemplateCodes` lists 27 codes (identity, profile, interest, member, onboarding, search, shortlist). They are constants only: no template text, versions, locales or variable schema. |
| Producers | Partial (bypass the brick) | Identity (`ChallengeDelivery`, `PasswordChangedNotice`, `OtpSignInService`), Member (`MemberNotificationSubscriber`), Profile (`ProfileNotificationSubscriber`), Interest (`InterestNotificationSubscriber`), Shortlist (`ShortlistNotificationSubscriber`, `shortlist.reminder`), Search (`SavedSearchAlertRunner`, `search.new_matches`) and the Onboarding system (`OnboardingNotifier`) call `INotificationDispatcher` directly, mostly on `InApp`. |
| Source-side retries | Partial (outside the brick) | Producer bricks run their own outboxes (e.g. `Shortlist.Domain/Entities/ShortlistOutboxMessage.cs` with `AttemptCount` and `MaximumAttempts`, `ShortlistOutboxDispatcher`), so a failed dispatch is retried by the source, not by Notification. No backoff, jitter or permanent/transient split. |
| Unit tests | Partial | `tests/Matrimony.Notification.Tests` covers intake, catalogues, templates and rendering, retry, leases and the delivery worker (cycle 2). |
| Portal screens | Missing | No notification centre, bell, preferences or admin screens in `apps/*`; `BrickRoute` has `'notifications'` (`packages/api-client/src/types/BrickRoute.ts`) but no `notificationsApi`. Only the Metadata Portal preference-profile editor has a "Notification channels" chip (`apps/metadata-portal/src/components/preferences/buildProfileRows.tsx`), which the brick does not read. |
| Permissions | Missing | No `NOTIFICATION.*` codes in the Identity catalogue. |

## Spec coverage

### Entities (18.2)

| Entity | Status | Notes |
|--------|--------|-------|
| Notification | Missing | `NotificationMessage` is a placeholder without any spec field (number, recipient, tenant, type, category, priority, source module/event, template code/version, payload reference, spec statuses, scheduled/completed times, idempotency key). |
| NotificationDelivery | Missing | No per-channel delivery record; `NotificationReceipt` is returned to the caller and dropped. |
| NotificationTemplate | Missing | Only code constants in `NotificationTemplateCodes`. |
| NotificationPreference | Missing | No channel/category preferences, quiet hours or time zone. `MemberUser.CanReceiveNotifications` (Member brick) exists but nothing reads it for delivery. |
| NotificationProvider | Missing | Provider is a single config value (`IntegrationOptions.Notifications`); no health, rate limit or config version. |
| NotificationSuppression | Missing | No opt-out, bounce or complaint list. |
| NotificationEventInbox | Missing | No inbox or deduplication on event id. |
| NotificationDigest | Missing | |
| NotificationAudit | Missing | |

### Delivery pipeline (18.3)

| Step | Status | Notes |
|------|--------|-------|
| 1 Receive versioned event or command | Partial | Producers call the dispatcher synchronously with a template code; there is no versioned notification event or command contract in SharedKernel. |
| 2 Validate schema/authenticity | Missing | |
| 3 Deduplicate event | Missing | A source outbox retry (e.g. Shortlist re-running all subscribers after one fails) can dispatch the same notification twice. |
| 4 Resolve recipient and allowed type | Missing | Recipient is a raw string (user id, phone or email) chosen by the producer; no recipient resolution through a SharedKernel contract. |
| 5 Consent, preference, suppression, quiet hours, safety | Missing | `IMemberConsentReader` (Member) and `IMemberBlockReader` (PrivacySafety) exist but are not used for notifications. |
| 6 Select published template and locale | Missing | |
| 7 Render allowlisted variables safely | Missing | No renderer. |
| 8 Create notification and delivery records | Missing | |
| 9 Enqueue | Missing | Dispatch is inline in the caller's transaction or job. |
| 10 Provider adapter sends | Partial | `LoggingNotificationChannel` only. |
| 11 Authenticated provider receipt | Missing | |
| 12 Bounded retry with backoff and jitter | Missing in brick | Only source outbox attempt counters. |
| 13 Stop on permanent failure | Missing | `NotificationReceipt` has no failure code or permanent flag. |
| 14 Status and metrics | Missing | |

### Template and channel rules (18.4)

| Rule | Status |
|------|--------|
| Schema-defined, allowlisted variables; no template injection; sanitized HTML email | Missing |
| Tenant customizes only approved content; mandatory security wording locked | Missing |
| Preview / test send behind permission | Missing |
| No private notes, sensitive fields, documents or credentials in content | Missing; see contradiction 2 below |
| Marketing needs consent and opt-out; suppression checked just before send | Missing |
| Quiet hours in recipient time zone | Missing |
| Transactional/security categories platform-defined (BR-18-02) | Missing |
| Deep links re-check authorization | Missing |
| Authenticated, deduplicated provider callbacks | Missing |
| Dead-letter queue and safe replay | Missing |
| Provider acceptance not treated as read | Partial: `NotificationReceipt.IsAccepted` only means accepted, but there is no read state at all. |

### APIs (18.5)

| Spec route | Status | Notes |
|------------|--------|-------|
| `GET /mine`, `GET /{id}` | Missing / unsafe | `GET /api/notifications` lists every record for anyone; `GET /{id}` has no ownership check. |
| `POST /{id}/read`, `POST /read-all`, `POST /{id}/dismiss` | Missing | |
| `GET/PUT /preferences` | Missing | |
| Admin templates (list, create, draft, publish, preview) | Missing | |
| `GET /admin/deliveries`, `GET/PUT /admin/providers/{id}` | Missing | |
| `GET/POST /admin/suppressions` | Missing | |
| `GET /admin/failed`, `POST /admin/failed/{id}/retry` | Missing | |
| `GET /admin/audit` | Missing | |
| `POST /webhooks/{provider}` with signature check | Missing | |
| Scaffold `POST /api/notifications`, `GET /statistics` | Not in spec | Anonymous create of empty records; should be removed or locked down. |

### Frontend and permissions (18.6)

| Item | Status |
|------|--------|
| Member centre: unread count, category filters, read/dismiss, deep links, empty/loading/error states (Public Portal) | Missing |
| Member notification preferences screen | Missing |
| Staff notifications in the Data Entry Portal | Missing |
| Admin: template editor, variable validation, locale preview, delivery monitoring, provider health, failed queue, suppression, audit (Metadata Portal) | Missing |
| api-client `notificationsApi`, query keys, types | Missing |
| 13 `NOTIFICATION.*` permissions seeded in Identity and used on endpoints | Missing |

### Acceptance criteria (18.7)

| ID | Criterion | Status |
|----|-----------|--------|
| NTF-001 | Duplicate source event creates no duplicate notification | Missing |
| NTF-002 | Unpublished template not used | Missing |
| NTF-003 | Unknown template variable rejected | Missing |
| NTF-004 | HTML rendered safely | Missing |
| NTF-005 | Channel/category preference applied | Missing |
| NTF-006 | Marketing suppression checked just before send | Missing |
| NTF-007 | Quiet hours use recipient time zone | Missing |
| NTF-008 | Permanent failure not retried | Missing |
| NTF-009 | Transient retries bounded | Partial (source outbox attempt cap only, no backoff) |
| NTF-010 | Provider callback authenticated and deduplicated | Missing |
| NTF-011 | Submitted and delivered distinguished | Missing |
| NTF-012 | Provider outage does not lose intent | Partial (source outboxes keep the event until `MaximumAttempts`; Identity OTP and password notices have no outbox) |
| NTF-013 | Replay creates no duplicate | Missing |
| NTF-014 | Sensitive payload excluded from logs | Violated (see contradiction 1) |
| NTF-015 | Tenant cannot alter mandatory security content | Missing |
| NTF-016 | Only recipient reads notification | Violated (anonymous list/find) |
| NTF-017 | Deep link reauthorizes | Missing |
| NTF-018 | Opt-out suppresses marketing | Missing |
| NTF-019 | Secrets use vault reference | Partial (no secrets exist yet; project rule keeps them out of appsettings) |
| NTF-020 | Dead-letter and monitoring exist | Missing |

### Stories (18.7)

| Story | Title | Status |
|-------|-------|--------|
| NTF-01 | Schema / inbox | Missing (placeholder table only) |
| NTF-02 | Templates / versioning | Missing (code constants only) |
| NTF-03 | Preferences | Missing |
| NTF-04 | Email adapter | Partial (logging adapter behind the socket) |
| NTF-05 | SMS adapter | Partial (logging adapter; `SmsOtpDelivery`) |
| NTF-06 | Push adapter | Partial (logging adapter) |
| NTF-07 | In-app centre | Missing (InApp channel only logs; nothing stored) |
| NTF-08 | Retry worker | Missing in brick |
| NTF-09 | Callbacks | Missing |
| NTF-10 | Suppression / quiet hours | Missing |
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
7. Ask each producer brick to move to the new contract (Interest first for US-18-01, then Identity, Shortlist, Search, Profile, Member, Onboarding).
8. NTF-04..06, NTF-09: real provider adapters and authenticated webhooks once providers are chosen.
9. NTF-11, NTF-12, NTF-14: tenant templates, admin monitoring screens, security and load tests.

## Cycle 2

Planned 2026-12-14 in [cycle-2.md](../process/cycles/cycle-2.md); stories in `jira/plan/backlog/14-notification.json`. Status here changes to Done when each story is verified in step 6.

| Gap (this file) | Story | Cycle 2 scope | Status |
|-----------------|-------|---------------|--------|
| P0 stop logging values; contradiction 1 | NTF-15 | Masked logging channel; `NotificationReceipt.FailureKind` and `FailureCode` | Planned |
| P0 entities, inbox, producer contract; contradictions 3 and 4 (scaffold routes, producers decide delivery) | NTF-01 | `UserNotification`, `NotificationDelivery`, `NotificationInboxEntry`, `NotificationOutboxMessage`; `INotificationRequestPublisher` over the event bus socket; scaffold routes removed | Built (migration `AddNotificationCore`; not yet verified) |
| P1 templates | NTF-02 | Minimal: seeded en-IN published templates, allowlisted variables, safe rendering; admin API and editor later | Built (migration `AddNotificationTemplates`; not yet verified) |
| P0 delivery worker; contradiction 5 (no retryable intent) for every producer except the secret senders | NTF-08 | Lease-based worker, full-jitter backoff, transient vs permanent, dead-letter state, 90-day retention | Built (migration `AddNotificationDeliveryRetry`; not yet verified) |
| P1 preferences and consent | NTF-03 | Category x channel preferences, Security and Transactional locks, marketing consent through `IConsentReader` (no suppression lists) | Built (migration `AddNotificationPreferences`; not yet verified) |
| P1 quiet hours | NTF-10 | Quiet hours in the member's IANA time zone, defer not drop | Built (columns in `AddNotificationPreferences`; not yet verified) |
| P0 member endpoints, api-client, centre; contradiction 2 (in-app lost) | NTF-07 | Recipient-only routes, bell with live unread count, `/notifications` screen | Planned |
| Alert spam (market CY2-7) | NTF-18 | Grouping by key and hourly external caps | Built (migration `AddNotificationGrouping`; not yet verified) |
| P1 migrate every producer | NTF-17 | Identity (password changed), Member, Profile (two subscribers), Search, Shortlist, Onboarding; Interest in INT-44 and Chat in CHAT-11 | Planned |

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

Still open after cycle 2 (later): suppression lists (opt-out, bounce, complaint), digests, provider webhooks and receipts (NTF-09), real provider adapters (NTF-04 to NTF-06), provider registry and admin monitoring (NTF-12), dead-letter replay (NTF-13), tenant templates (NTF-11), staff notifications in the Data Entry Portal, family copy, recipient contact resolution (`IRecipientContactReader`), device-token registration for push, `NOTIFICATION.*` permissions, `MemberDeletionRequested` clean-up, and security and load tests (NTF-14).
