# Admin - Requirements

**Brick:** 19.Admin (Trust & Platform)
**Status:** Draft, derived from the platform diagram. Review and correct before implementation.
**Owner:** _TBD_
**Last updated:** 2026-11-30

## 1. Purpose

Back-office for the platform team: moderation, configuration, approvals and the audit log.

## 2. Actors

- Platform Admin
- Support Agent

## 3. Portal usage

| Portal | Usage |
|--------|-------|
| Public Portal | Not used |
| Data Entry Portal | Support tools for bureau staff |
| Metadata Portal | Main home of admin features |

## 4. User stories

| ID | Story |
|----|-------|
| US-19-01 | As a platform admin, I want to search any member and see their history. |
| US-19-02 | As a support agent, I want to reset a member's account on request. |
| US-19-03 | As a platform admin, I want an audit log of every administrative change. |

## 5. Functional requirements

| ID | Requirement |
|----|-------------|
| FR-19-01 | Member lookup with full history (support view). |
| FR-19-02 | User moderation actions. |
| FR-19-03 | Plan, tenant and configuration management (through the owning bricks). |
| FR-19-04 | Audit log of administrative actions: who, what, when, before/after. |

## 6. Business rules

| ID | Rule |
|----|------|
| BR-19-01 | Every admin action is audited. |
| BR-19-02 | Support agents cannot see ID documents or payment details. |

## 7. Non-functional requirements

| ID | Requirement |
|----|-------------|
| NFR-19-01 | Audit log is append-only. |
| NFR-19-02 | Works on mobile, tablet and laptop screens, as web and as Android / iOS apps. |
| NFR-19-03 | Tenant isolation, audit logging and subscription feature gates apply to every operation. |

## 8. Data

- AuditEntry: Id, ActorId, Action, EntityType, EntityId, Before, After, OccurredOn

## 9. Integration events

- Consumes audit-worthy events from all bricks.

## 10. Acceptance criteria

_Add Given / When / Then scenarios per user story._

## 11. Open questions

- [ ] Audit log retention period?
