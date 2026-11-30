# Notification - Requirements

**Brick:** 18.Notification (Trust & Platform)
**Status:** Draft, derived from the platform diagram. Review and correct before implementation.
**Owner:** _TBD_
**Last updated:** 2026-11-30

## 1. Purpose

Tell members and staff about important events through email, SMS, WhatsApp, push and in-app notifications.

## 2. Actors

- Member
- Staff
- System

## 3. Portal usage

| Portal | Usage |
|--------|-------|
| Public Portal | Notification centre and preferences |
| Data Entry Portal | Staff notifications |
| Metadata Portal | Manage templates and channels |

## 4. User stories

| ID | Story |
|----|-------|
| US-18-01 | As a member, I want to be notified when someone sends me an interest. |
| US-18-02 | As a member, I want to choose which notifications I receive and how. |
| US-18-03 | As a platform admin, I want to edit message templates without a release. |

## 5. Functional requirements

| ID | Requirement |
|----|-------------|
| FR-18-01 | Channels: email, SMS, WhatsApp, push (Expo push / FCM / APNs), in-app. |
| FR-18-02 | Templates with placeholders, per language. |
| FR-18-03 | Member notification preferences per event and channel. |
| FR-18-04 | Background delivery with retries (Hangfire). |
| FR-18-05 | In-app notification centre with read/unread. |

## 6. Business rules

| ID | Rule |
|----|------|
| BR-18-01 | Respect quiet hours and opt-outs. |
| BR-18-02 | Transactional messages (OTP) bypass marketing opt-outs. |

## 7. Non-functional requirements

| ID | Requirement |
|----|-------------|
| NFR-18-01 | OTP messages delivered within 30 seconds. |
| NFR-18-02 | Works on mobile, tablet and laptop screens, as web and as Android / iOS apps. |
| NFR-18-03 | Tenant isolation, audit logging and subscription feature gates apply to every operation. |

## 8. Data

- NotificationMessage: Id, RecipientId, Channel, TemplateCode, Status, SentOn

## 9. Integration events

- Consumes events from Interest, Chat, Matching, Subscription, Payment, Crm.

## 10. Acceptance criteria

_Add Given / When / Then scenarios per user story._

## 11. Open questions

- [ ] SMS and WhatsApp providers?
- [ ] Supported languages?
