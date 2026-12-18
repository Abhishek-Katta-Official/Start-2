# Notification - Requirements

**Brick:** 18.Notification (Trust & Platform)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `notification`
**MVP:** In-app, email and SMS for OTP, interests, approvals and payments. WhatsApp and push in V1.
**Last updated:** 2026-12-18

## 1. Purpose

One provider abstraction for email, SMS, push, in-app and WhatsApp, driven by domain events and member preferences.

## 2. Actors

| Actor | Responsibility |
|----|----|
| Member | Receives notifications and sets preferences |
| Super Admin | Manages templates |
| System | Delivers with retries |

## 3. Portal usage

| Portal | Usage |
|----|----|
| Public Portal | Notification centre and preferences |
| Data Entry Portal | Staff notifications |
| Metadata Portal | Templates, channels, languages |

## 4. User stories

| ID | Story | Priority |
|----|----|----|
| US-18-01 | As a member, I want to be notified when I receive or get a response to an interest. | P0 |
| US-18-02 | As a member, I want to choose which notifications I get on which channel. | P1 |
| US-18-03 | As a super admin, I want to edit templates without a release. | P2 |

## 5. Acceptance criteria

**Delivery**

- **Given** InterestAccepted is raised **when** the notification handler runs **then** the member is notified on each channel they enabled.
- **Given** an SMS provider call fails **when** the job retries **then** it retries with back-off and records each attempt.

## 6. Functional requirements

| ID | Requirement |
|----|----|
| FR-18-01 | Channels: email, SMS, push, in-app, WhatsApp. |
| FR-18-02 | Templates with placeholders per language. |
| FR-18-03 | Member notification preferences per event and channel. |
| FR-18-04 | Background delivery with retries (Hangfire) and delivery attempts. |
| FR-18-05 | In-app notification centre with read/unread. |
| FR-18-06 | Cycle 2 (NTF-01, NTF-17): every producer publishes a NotificationRequest through INotificationRequestPublisher (SharedKernel), carried on the event bus socket; an inbox de-duplicates on (SourceModule, SourceEventId, RecipientUserId, TypeCode). |
| FR-18-07 | Cycle 2 (NTF-07): GET /api/notifications/mine, /mine/unread-count, /{id}, POST /{id}/read, /read-all, /{id}/dismiss (recipient only); bell with a live unread count through the realtime socket and a polling fallback. |
| FR-18-08 | Cycle 2 (NTF-03, NTF-10): preferences per category (Transactional, Security, Service, Marketing) and channel; quiet hours in the member's time zone (defer, never drop). |

## 7. Business rules

| ID | Rule |
|----|----|
| BR-18-01 | Respect opt-outs and quiet hours. |
| BR-18-02 | Transactional messages (OTP, payment) bypass marketing opt-outs. |
| BR-18-03 | Security is always on; Transactional is always on in-app (NTF-03). |
| BR-18-04 | Marketing on Email, SMS or WhatsApp needs the preference and an active MARKETING_<CHANNEL> consent through IConsentReader, checked right before send (NTF-03). |
| BR-18-05 | One-time codes and tokens (OTP, contact verification, password reset, tenant invitation) never enter the brick; they stay on the secret-delivery socket path (NTF-01, NTF-17). |
| BR-18-06 | Transient failures retry with full-jitter exponential backoff (30 s base, 1 h cap, 6 attempts); permanent failures stop at once (NTF-08). |

## 8. Domain model

**Aggregate root:** UserNotification

| Entity | Table |
|----|----|
| UserNotification | notification.UserNotifications |
| NotificationDelivery | notification.NotificationDeliveries |
| NotificationInboxEntry | notification.NotificationInboxEntries |
| NotificationTemplate | notification.NotificationTemplates |
| NotificationPreference | notification.NotificationPreferences |
| NotificationRecipientSetting | notification.NotificationRecipientSettings |
| NotificationOutboxMessage | notification.NotificationOutboxMessages |

## 9. Domain events

| Direction | Events |
|----|----|
| Publishes | NotificationCreated, NotificationsRead, NotificationDeliveryFailed, NotificationPreferencesChanged |
| Consumes | notification.requested.v1 (event bus, from every producer), UserRegistered, InterestSent, InterestAccepted, MessageSent, MatchRecommendationCreated, PaymentSucceeded, SubscriptionExpired, VerificationApproved, VerificationRejected, MeetingScheduled |

## 10. Non-functional requirements

| ID | Requirement |
|----|----|
| NFR-18-01 | OTP delivered within 30 s. |
| NFR-18-02 | Availability 99.9% or better. |
| NFR-18-03 | API P95 under 500 ms for normal operations; search P95 under 1 s. |
| NFR-18-04 | Encryption in transit and at rest. |
| NFR-18-05 | Tenant isolation is mandatory: tenant context comes from the authenticated identity, never from a client-supplied tenantId. |
| NFR-18-06 | Every administrative and matchmaker action is audited (actor, tenant, action, entity, old and new value, IP, user agent, correlation id). |
| NFR-18-07 | Privacy is member-controlled and enforced on the server. |
| NFR-18-08 | DPDP Act (India) and applicable privacy obligations; soft delete is not legal erasure, so a separate anonymization workflow is required. |
| NFR-18-09 | WCAG-oriented accessibility; OWASP-oriented security. |
| NFR-18-10 | Logs, metrics and traces through OpenTelemetry. |
| NFR-18-11 | Works on phone, tablet and laptop, in browsers and as Android / iOS apps. |

## 11. Jira traceability

- SDLC epic: [SCRUM-103 EPIC-15: Communication](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-103) (Idea)
- Journey phases: [Phase 4 Engagement](../../../docs/requirements/phase-4-engagement.md), [Phase 5 Connection](../../../docs/requirements/phase-5-connection.md), [Phase 6 Outcome](../../../docs/requirements/phase-6-outcome.md), [Phase 7 Cross-cutting Platform](../../../docs/requirements/phase-7-cross-cutting-platform.md)

## 12. Open questions

- [ ] SMS and WhatsApp providers?
- [ ] Supported languages at launch?

## 13. Sources

- [Planning Business Model flow PHASE: 2](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278162) (local copy: `jira/confluence/1278162-planning-business-model-flow-phase-2.md`)
