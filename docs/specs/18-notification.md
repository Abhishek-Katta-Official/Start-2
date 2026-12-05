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
