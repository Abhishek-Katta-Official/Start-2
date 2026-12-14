# 18. NOTIFICATION

Source: "Start Project System Requirements Baseline — Modules 09 to 20", version 1.0, 05 December 2026. Read [00-platform-baseline.md](00-platform-baseline.md) first for the common rules and the project adaptations.

```text
18.1 PURPOSE

Notification reliably delivers approved platform events/messages through
in-app, email, SMS, push and other explicitly approved providers. The
originating module owns the business event; Notification owns delivery
orchestration, templates, preferences, retries, suppression and delivery
receipts.

18.2 ENTITIES

Notification: Id, NotificationNumber, RecipientUserId/MemberId,
TenantId, NotificationType, Category (TRANSACTIONAL, SECURITY, SERVICE,
MARKETING), Priority, SourceModule, SourceEventId, TemplateCode,
TemplateVersion, minimal PayloadReference, Status (PENDING, PROCESSING,
SENT, PARTIALLY_SENT, FAILED, CANCELLED, SUPPRESSED), CreatedAtUtc,
ScheduledAtUtc, CompletedAtUtc, IdempotencyKey.

NotificationDelivery: Id, NotificationId, Channel, Provider,
ProviderMessageReference, Status (QUEUED, SUBMITTED, DELIVERED, FAILED,
BOUNCED, REJECTED, SUPPRESSED), AttemptCount, LastAttemptAtUtc,
DeliveredAtUtc, FailureCode, NextRetryAtUtc.

NotificationTemplate: Id, TenantId nullable, TemplateCode, Channel,
Locale, SubjectTemplate, BodyTemplate, Version, Status (DRAFT,
PUBLISHED, RETIRED), AllowedVariablesSchema, EffectiveFromUtc. Published
version immutable.

NotificationPreference: UserId/MemberId, Channel, Category, Enabled,
QuietHoursStart/End, TimeZoneId, UpdatedAtUtc.

NotificationProvider: ProviderCode, Channel, Environment,
CredentialReference, Status, RateLimit, HealthState, ConfigVersion.
Secrets in vault, never plaintext.

NotificationSuppression: Recipient, Channel, Reason, StartAtUtc,
EndAtUtc, Source. Includes opt-out, bounce and complaint.

NotificationEventInbox: EventId, SourceModule, ReceivedAtUtc,
ProcessingStatus; unique event identity.

NotificationDigest: Recipient, Category, Window, ScheduledAtUtc, Status.

NotificationAudit: Template/preference/suppression/provider/admin action
records.

18.3 DELIVERY PIPELINE

1.  Receive versioned event or internal command.
2.  Validate schema/authenticity.
3.  Deduplicate event.
4.  Resolve recipient and allowed notification type.
5.  Evaluate consent, preference, suppression, quiet hours and safety.
6.  Select published template and locale.
7.  Render only allowlisted variables with safe escaping.
8.  Create notification and delivery records.
9.  Enqueue.
10. Provider adapter sends.
11. Process authenticated provider receipt.
12. Retry transient failures with bounded exponential backoff/jitter.
13. Stop on permanent failure.
14. Record status and metrics.

Delivery is at-least-once internally; exactly-once delivery by external
providers cannot be assumed.

18.4 TEMPLATE/CHANNEL RULES

-   Variables schema-defined and allowlisted.
-   Prevent template injection and arbitrary scripts.
-   Sanitize HTML email.
-   Tenant can customize only approved content; cannot weaken platform
    legal/security wording.
-   Preview/test send requires permission.
-   Never include private notes, sensitive profile fields, identity
    documents or payment credentials.
-   Marketing requires applicable consent and opt-out.
-   Check suppression immediately before send.
-   Quiet hours timezone-aware.
-   Transactional/security category rules are platform-defined and
    legally reviewed.
-   Deep links re-check resource authorization.
-   Provider callback authenticated and deduplicated.
-   Dead-letter queue and safe replay tooling required.
-   Provider acceptance is not proof of human reading.

18.5 APIS

Base: /api/v1/notifications GET /mine; GET /{id}; POST /{id}/read; POST
/read-all; POST /{id}/dismiss GET/PUT /preferences Admin: GET/POST
/admin/templates PUT /admin/templates/{id}/draft POST
/admin/templates/{id}/publish POST /admin/templates/{id}/preview GET
/admin/deliveries GET/PUT /admin/providers/{id} GET/POST
/admin/suppressions GET /admin/failed POST /admin/failed/{id}/retry GET
/admin/audit POST /webhooks/{provider} (signature verification required)

18.6 FRONTEND/PERMISSIONS

Member centre: unread count, category filters, read/dismiss,
preferences, authorized deep links, empty/loading/error states. Admin:
template editor, variable validation, locale preview, delivery
monitoring, provider health, failed queue, suppression and audit.

Permissions: NOTIFICATION.VIEW.OWN, NOTIFICATION.READ,
NOTIFICATION.DISMISS, NOTIFICATION.PREFERENCE.VIEW,
NOTIFICATION.PREFERENCE.UPDATE, NOTIFICATION.TEMPLATE.VIEW,
NOTIFICATION.TEMPLATE.MANAGE, NOTIFICATION.TEMPLATE.PUBLISH,
NOTIFICATION.PROVIDER.MANAGE, NOTIFICATION.DELIVERY.VIEW,
NOTIFICATION.DELIVERY.RETRY, NOTIFICATION.SUPPRESSION.MANAGE,
NOTIFICATION.AUDIT.VIEW.

18.7 ACCEPTANCE/JIRA

NTF-001 duplicate source event creates no duplicate logical
notification. NTF-002 unpublished template not used. NTF-003 unknown
template variable rejected. NTF-004 HTML rendered safely. NTF-005
channel/category preference applied. NTF-006 marketing suppression
checked immediately before send. NTF-007 quiet hours use recipient
timezone. NTF-008 permanent failure not retried. NTF-009 transient
failure retries bounded. NTF-010 provider callback
authenticated/deduplicated. NTF-011 submitted/delivered distinguished.
NTF-012 provider outage does not lose intent. NTF-013 replay creates no
duplicate. NTF-014 sensitive payload excluded from logs. NTF-015 tenant
cannot alter mandatory security content. NTF-016 only recipient reads
notification. NTF-017 deep link reauthorizes. NTF-018 opt-out suppresses
marketing. NTF-019 secrets use vault reference. NTF-020 dead-letter and
monitoring exist.

Stories: NTF-01 schema/inbox; NTF-02 templates/versioning; NTF-03
preferences; NTF-04 email adapter; NTF-05 SMS adapter; NTF-06 push
adapter; NTF-07 in-app centre; NTF-08 retry worker; NTF-09 callbacks;
NTF-10 suppression/quiet hours; NTF-11 tenant templates; NTF-12 admin
monitoring; NTF-13 dead-letter/replay; NTF-14 security/consent/load
tests.
```

## Project additions: cycle 2 (2026-12-14)

Added by lifecycle step 3 for cycle 2 ([cycle-2.md](../process/cycles/cycle-2.md)). Stories are in `jira/plan/backlog/14-notification.json`. Spec stories NTF-01, NTF-02 (minimal: seeded en-IN templates, no admin editor), NTF-03, NTF-07, NTF-08 and NTF-10 (quiet hours only; suppression lists later) are in scope; NTF-15 to NTF-18 are project additions. The spec's `Notification` entity is `UserNotification` and `NotificationEventInbox` is `NotificationInboxEntry` (an entity is never named like its brick).

| Rule code | Rule | Story |
|-----------|------|-------|
| `integrations.notification_log_masked` | The logging channel writes channel, template code, masked recipient and a value count only; never values. | NTF-15 |
| `integrations.notification_failure_kind` | Every channel adapter classifies a failed send as Transient or Permanent (`NotificationReceipt.FailureKind`, `FailureCode`). | NTF-15 |
| `notification.inbox_unique` | The inbox is unique on (SourceModule, SourceEventId, RecipientUserId, TypeCode); duplicates are acknowledged, never processed again. | NTF-01 |
| `notification.type_catalogue` | `NotificationTypeCatalogue` alone maps a type to category, priority, default channels, allowed variables, deep-link pattern and group policy; producers never choose channels. | NTF-01 |
| `notification.no_secrets` | One-time codes and tokens (OTP, contact verification, password reset, tenant invitation) never enter the brick; they stay on the secret-delivery path. | NTF-01, NTF-17 |
| `notification.minimal_payload` | Requests carry ids, codes and short allowed display values; stored payload at most 4 KB; never notes, sensitive fields, documents or payment data. | NTF-01 |
| `notification.deep_link_allowlist` | Deep links must match the type's route pattern; the target screen re-authorizes through its own API. | NTF-01, NTF-07 |
| `notification.persist_before_send` | Notification, deliveries, inbox entry and outbox message are saved together; channels are called only by the worker after commit. | NTF-01 |
| `notification.template_published_only` | Only the one Published version of (code, channel, locale) is used; published versions are immutable. | NTF-02 |
| `notification.variables_allowlisted` | Templates use `{{name}}` placeholders only; unknown variables in the request or template are refused. | NTF-02 |
| `notification.safe_render` | Values are HTML-encoded for Email and plain for other channels; Sms 160 and Push 120 characters. | NTF-02 |
| `notification.lock_screen_safe` | Push and Sms text never contains names, message text or profile details. | NTF-02 |
| `notification.retry_backoff` | Full-jitter exponential backoff: random(0, min(30 s x 2^(attempt-1), 1 h)), at most 6 attempts, then Failed (dead-letter). | NTF-08 |
| `notification.permanent_stops` | Permanent failures are never retried. | NTF-08 |
| `notification.delivery_lease` | Deliveries are claimed with a 2-minute lease under optimistic concurrency, so several API pods never send the same attempt twice. | NTF-08 |
| `notification.retention` | Notifications and deliveries are deleted after 90 days; inbox entries after 30 days (owner request R-45). | NTF-08 |
| `notification.security_always_on` | Security is always on (in-app and the type's external channel); Transactional is always on in-app. | NTF-03 |
| `notification.marketing_consent` | Marketing on Email, Sms or WhatsApp needs the preference and an active `MARKETING_<CHANNEL>` consent through `IConsentReader`, checked right before send and failing closed. | NTF-03 |
| `notification.preference_version` | Preference saves need `expectedVersion`; stale saves return 409 `notification.concurrent_change`. | NTF-03 |
| `notification.quiet_hours_defer` | During quiet hours Push, Sms and WhatsApp for Service and Marketing are deferred to the window's end (never dropped); Security, Transactional and Urgent are exempt. | NTF-10 |
| `notification.time_zone_iana` | Quiet hours use the member's IANA time zone (default Asia/Kolkata); windows may cross midnight. | NTF-10 |
| `notification.recipient_only` | Member routes return only the caller's notifications; another member's id returns 404 `notification.not_found`. | NTF-07 |
| `notification.realtime_hint` | After commit the outbox pushes `notification.created` and `notification.unread_changed` (ids and counts only) to the recipient through `IRealtimePublisher`. | NTF-07 |
| `notification.polling_fallback` | Clients poll the unread count every 60 s only while realtime is not connected. | NTF-07 |
| `notification.group_unread` | A request with a group key merges into the newest unread item with that key (count + 1). | NTF-18 |
| `notification.external_cap` | External sends are capped per recipient, type and hour (interest.received 3); extras are suppressed `rate_capped` (owner request R-43). | NTF-18 |
| `notification.producers_use_contract` | Producers call `INotificationRequestPublisher`; only the allowlisted secret senders call `INotificationDispatcher` (architecture test). | NTF-17 |

Routes added: `GET /api/notifications/mine`, `GET /api/notifications/mine/unread-count`, `GET /api/notifications/{id}`, `POST /api/notifications/{id}/read`, `POST /api/notifications/read-all`, `POST /api/notifications/{id}/dismiss`, `GET|PUT /api/notifications/preferences` (all `SignedIn`, recipient only). The scaffold `GET /api/notifications` and `POST /api/notifications` are removed; `GET /api/notifications/statistics` stays staff-only. Admin, webhook and provider routes of 18.5 are later.

Error codes: `notification.not_found` 404, `notification.concurrent_change` 409, `notification.preference_locked`, `notification.invalid_channel`, `notification.invalid_time_zone`, `notification.invalid_quiet_hours`, `notification.invalid_cursor` 400. Inbox outcomes (not HTTP): `notification.unknown_type`, `notification.invalid_deep_link`, `notification.payload_too_large`, `notification.template_not_published`, `notification.unknown_variable`, `notification.duplicate`.

Events: consumes `notification.requested.v1` from the event bus socket; publishes `NotificationCreated`, `NotificationsRead`, `NotificationDeliveryFailed` and `NotificationPreferencesChanged` through `NotificationOutboxMessages`.
