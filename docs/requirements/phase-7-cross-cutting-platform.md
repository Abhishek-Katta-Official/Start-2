# Phase 7: Cross-cutting Platform

> Privacy & Safety | Notifications | Audit Log | Tenant Isolation | Subscription Feature Gates

| Stories | Story points | Implemented | Bricks |
|----|----|----|----|
| 8 | 32 | 3 of 8 | 17.PrivacySafety, 18.Notification, 19.Admin, 10.Tenant, 14.Subscription, 01.Identity |

## 1. Goal

Guarantee privacy, safety, traceability, bureau isolation and plan entitlements on every step of the journey.

## 2. Journey steps

1. Applies to every step

## 3. End-to-end flow

Every request -> authenticated identity -> tenant context -> feature gate check -> privacy and block rules -> action -> audit entry -> domain event -> notifications by member preference.

## 4. Actors

| Actor | Role in this phase |
|----|----|
| Every user | Benefits from privacy and notifications |
| Moderator | Handles reports |
| Platform admin | Audits and configures |

## 5. Portals and screens

| Portal | Screens |
|----|----|
| Public Portal | Privacy settings, notification centre, block and report |
| Data Entry Portal | Moderation queue |
| Metadata Portal | Audit log, feature flags, master data, templates |

## 6. User stories

| ID | Story | Priority | Points | Portal | Epic | Jira | Status |
|----|----|----|----|----|----|----|----|
| JP7-01 | **Control who sees my details**: As a member, I want to choose who sees my photos, income and horoscope, so that I control my privacy. | P0 | 5 | Public | EPIC-14 Profile Verification & Privacy | [SCRUM-170](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-170) | Planned |
| JP7-02 | **Block a member**: As a member, I want to block someone, so that they can never contact or see me. | P0 | 3 | Public | EPIC-14 Profile Verification & Privacy | [SCRUM-171](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-171) | Planned |
| JP7-03 | **Report abuse**: As a member, I want to report a profile, so that moderators can act. | P1 | 3 | Public | EPIC-14 Profile Verification & Privacy | [SCRUM-172](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-172) | Planned |
| JP7-04 | **Get notified about important events**: As a member, I want notifications for interests, approvals and messages, so that I don't miss anything. | P0 | 5 | Public | EPIC-15 Communication | [SCRUM-173](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-173) | Planned |
| JP7-05 | **Audit staff actions**: As a platform admin, I want every staff change recorded, so that actions are traceable. | P0 | 3 | Metadata | EPIC-18 Administration & Reporting | [SCRUM-174](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-174) | Implemented |
| JP7-06 | **Isolate bureau data**: As a bureau, I want my data invisible to other bureaus, so that client information stays private. | P0 | 5 | Data Entry | EPIC-10 Multi-Tenant & Branch Management | [SCRUM-175](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-175) | Planned |
| JP7-07 | **Enforce plan feature gates**: As the business, I want features unlocked only by the right plan, so that plans have value. | P0 | 5 | Public | EPIC-17 Subscription & Payments | [SCRUM-176](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-176) | Implemented |
| JP7-08 | **Role-based access to portals**: As the platform, I want staff-only APIs protected by role, so that members cannot use staff features. | P0 | 3 | Data Entry | EPIC-09 Authentication & Authorization | [SCRUM-177](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-177) | Implemented |

## 7. Acceptance criteria

### JP7-01 Control who sees my details

- **Given** I set photos to Accepted Connections **when** a non-connected member views me **then** my photos are hidden.

### JP7-02 Block a member

- **Given** I block a member **when** either of us searches **then** we don't see each other.

### JP7-03 Report abuse

- **Given** I report a profile **when** a moderator opens the queue **then** the report is there with my reason.

### JP7-04 Get notified about important events

- **Given** my profile is approved **when** the event is raised **then** I get an in-app notification.

### JP7-05 Audit staff actions

- **Given** a matchmaker approves a profile **when** it is saved **then** the record keeps who approved it and when.

### JP7-06 Isolate bureau data

- **Given** I am Bureau A staff **when** I call any API **then** I never see Bureau B records.

### JP7-07 Enforce plan feature gates

- **Given** a Free member uses an advanced search filter **when** the request is processed **then** the filter is refused with an upgrade message.

### JP7-08 Role-based access to portals

- **Given** I am signed in as a member **when** I call the verification queue API **then** I get 403 Forbidden.

## 8. Functional requirements

| ID | Requirement |
|----|----|
| FR-P7-01 | Field and photo visibility levels; block and report. |
| FR-P7-02 | Email, SMS, WhatsApp, push and in-app notifications with templates and preferences. |
| FR-P7-03 | Append-only audit log of admin and matchmaker actions. |
| FR-P7-04 | Tenant resolved from the token; EF Core query filters isolate tenant data. |
| FR-P7-05 | Feature gates checked through the subscription brick (cached). |

## 9. Business rules

| ID | Rule |
|----|----|
| BR-P7-01 | Never trust a tenantId from the client. |
| BR-P7-02 | Privacy is enforced on the server. |
| BR-P7-03 | Soft delete is not legal erasure; DPDP erasure has its own workflow. |

## 10. API endpoints

- `GET/PUT /api/privacy-safety/settings`
- `GET /api/notifications`
- `GET /api/admin/audit`
- `GET /api/subscriptions/me/features`

## 11. Domain events

`MemberBlocked`, `MemberReported`, `ConfigurationChanged`

## 12. Out of scope for this phase

- Nothing

## 13. Open questions

- [ ] Audit log retention period?
- [ ] SMS and WhatsApp providers?

## 14. Brick details

- [17.PrivacySafety](../../src/Bricks/17.PrivacySafety/REQUIREMENTS.md)
- [18.Notification](../../src/Bricks/18.Notification/REQUIREMENTS.md)
- [19.Admin](../../src/Bricks/19.Admin/REQUIREMENTS.md)
- [10.Tenant](../../src/Bricks/10.Tenant/REQUIREMENTS.md)
- [14.Subscription](../../src/Bricks/14.Subscription/REQUIREMENTS.md)
- [01.Identity](../../src/Bricks/01.Identity/REQUIREMENTS.md)
