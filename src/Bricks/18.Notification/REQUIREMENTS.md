# Notification - Requirements

**Brick:** 18.Notification (Trust & Platform)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `notification`
**MVP:** In-app, email and SMS for OTP, interests, approvals and payments. WhatsApp and push in V1.
**Last updated:** 2026-12-02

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

## 7. Business rules

| ID | Rule |
|----|----|
| BR-18-01 | Respect opt-outs and quiet hours. |
| BR-18-02 | Transactional messages (OTP, payment) bypass marketing opt-outs. |

## 8. Domain model

**Aggregate root:** Notification

| Entity | Table |
|----|----|
| Template | notification.templates |
| Notification | notification.notifications |
| NotificationPreference | notification.notification_preferences |
| DeliveryAttempt | notification.delivery_attempts |
| NotificationEvent | notification.notification_events |

## 9. Domain events

| Direction | Events |
|----|----|
| Publishes | None |
| Consumes | UserRegistered, InterestSent, InterestAccepted, MessageSent, MatchRecommendationCreated, PaymentSucceeded, SubscriptionExpired, VerificationApproved, VerificationRejected, MeetingScheduled |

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
