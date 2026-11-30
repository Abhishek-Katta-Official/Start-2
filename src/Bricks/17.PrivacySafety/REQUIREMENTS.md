# PrivacySafety - Requirements

**Brick:** 17.PrivacySafety (Trust & Platform)
**Status:** Draft, derived from the platform diagram. Review and correct before implementation.
**Owner:** _TBD_
**Last updated:** 2026-11-30

## 1. Purpose

Protect members: control who sees photos and contact details, and handle blocking, reporting and abuse.

## 2. Actors

- Member
- Moderator

## 3. Portal usage

| Portal | Usage |
|--------|-------|
| Public Portal | Privacy settings, block, report |
| Data Entry Portal | Moderation queue |
| Metadata Portal | Configure privacy defaults and abuse categories |

## 4. User stories

| ID | Story |
|----|-------|
| US-17-01 | As a member, I want to show my photos only to members I accepted. |
| US-17-02 | As a member, I want to block someone so they can never contact me. |
| US-17-03 | As a moderator, I want to review reports and suspend abusive members. |

## 5. Functional requirements

| ID | Requirement |
|----|-------------|
| FR-17-01 | Photo visibility: everyone, premium members, accepted interests only. |
| FR-17-02 | Contact unlock policy: contact details shown only after acceptance and per plan. |
| FR-17-03 | Block and unblock members. |
| FR-17-04 | Report a profile or message with a category; moderation queue with actions (warn, suspend, ban). |

## 6. Business rules

| ID | Rule |
|----|------|
| BR-17-01 | Blocking is mutual and immediate across Search, Matching, Interest and Chat. |
| BR-17-02 | Privacy rules are checked on the server, never only in the UI. |

## 7. Non-functional requirements

| ID | Requirement |
|----|-------------|
| NFR-17-01 | Reports acknowledged within 24 hours. |
| NFR-17-02 | Works on mobile, tablet and laptop screens, as web and as Android / iOS apps. |
| NFR-17-03 | Tenant isolation, audit logging and subscription feature gates apply to every operation. |

## 8. Data

- AbuseReport: Id, ReporterMemberId, ReportedMemberId, Category, Details, Status

## 9. Integration events

- Publishes `MemberBlocked`, `MemberSuspended`.

## 10. Acceptance criteria

_Add Given / When / Then scenarios per user story._

## 11. Open questions

- [ ] Automatic suspension after N reports?
