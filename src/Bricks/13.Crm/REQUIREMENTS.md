# Crm - Requirements

**Brick:** 13.Crm (Bureau Network)
**Status:** Draft, derived from the platform diagram. Review and correct before implementation.
**Owner:** _TBD_
**Last updated:** 2026-11-30

## 1. Purpose

Track assisted members from first enquiry through meetings and family discussions to marriage.

## 2. Actors

- Matchmaker
- Bureau Admin

## 3. Portal usage

| Portal | Usage |
|--------|-------|
| Public Portal | Enquiry form for the assisted path |
| Data Entry Portal | Leads, follow-ups, meetings, notes |
| Metadata Portal | Configure lead stages and sources |

## 4. User stories

| ID | Story |
|----|-------|
| US-13-01 | As a matchmaker, I want to record a new enquiry and follow it up. |
| US-13-02 | As a matchmaker, I want to schedule a meeting between two families and record the outcome. |
| US-13-03 | As a bureau admin, I want to see the pipeline by stage. |

## 5. Functional requirements

| ID | Requirement |
|----|-------------|
| FR-13-01 | Leads with source, stage and owner. |
| FR-13-02 | Follow-up tasks with due dates and reminders. |
| FR-13-03 | Meetings: participants, date, location, outcome. |
| FR-13-04 | Notes and family discussion records per member. |
| FR-13-05 | Convert a lead into a member. |

## 6. Business rules

| ID | Rule |
|----|------|
| BR-13-01 | CRM data is tenant-private. |

## 7. Non-functional requirements

| ID | Requirement |
|----|-------------|
| NFR-13-01 | Overdue follow-ups appear on the matchmaker dashboard. |
| NFR-13-02 | Works on mobile, tablet and laptop screens, as web and as Android / iOS apps. |
| NFR-13-03 | Tenant isolation, audit logging and subscription feature gates apply to every operation. |

## 8. Data

- CrmLead: Id, TenantId, OwnerMatchmakerId, Source, Stage, NextFollowUpOn

## 9. Integration events

- Publishes `MeetingScheduled` (consumed by Notification).

## 10. Acceptance criteria

_Add Given / When / Then scenarios per user story._

## 11. Open questions

- [ ] What are the lead stages?
- [ ] Integration with WhatsApp Business for follow-ups?
