# CRM - Requirements

**Brick:** 13.Crm (Bureau Network)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `crm`
**MVP:** Leads, sources, assignment, follow-ups, notes, pipeline.
**Last updated:** 2026-12-04

## 1. Purpose

Track assisted customers from first enquiry to conversion and retention: leads, sources, follow-ups, calls, notes, tasks, interactions and pipeline.

## 2. Actors

| Actor | Responsibility |
|----|----|
| Matchmaker | Works leads |
| Branch Manager | Monitors pipeline |

## 3. Portal usage

| Portal | Usage |
|----|----|
| Public Portal | Enquiry form for the assisted path |
| Data Entry Portal | Leads, follow-ups, calls, notes, pipeline |
| Metadata Portal | Lead sources and stages |

## 4. User stories

| ID | Story | Priority |
|----|----|----|
| US-13-01 | As a matchmaker, I want to record an enquiry and schedule a follow-up so that leads aren't lost. | P0 |
| US-13-02 | As a branch manager, I want to see the pipeline by stage so that I can forecast conversions. | P1 |

## 5. Acceptance criteria

**Lead lifecycle**

- **Given** a lead is Qualified **when** the matchmaker creates the member profile **then** the lead moves to Profile Created and links to the member.
- **Given** a follow-up is overdue **when** the matchmaker opens the dashboard **then** it appears at the top.

## 6. Functional requirements

| ID | Requirement |
|----|----|
| FR-13-01 | Leads with source, status, owner. |
| FR-13-02 | Activities: calls, notes, tasks, follow-ups, interactions. |
| FR-13-03 | Lead assignment to matchmakers. |
| FR-13-04 | Convert lead to member. |
| FR-13-05 | Pipeline and conversion reports. |

## 7. Business rules

| ID | Rule |
|----|----|
| BR-13-01 | CRM data is tenant-private. |
| BR-13-02 | Lost leads keep a reason. |

## 8. Domain model

**Aggregate root:** Lead

| Entity | Table |
|----|----|
| Lead | crm.leads |
| LeadSource | crm.lead_sources |
| LeadAssignment | crm.lead_assignments |
| CrmActivity | crm.activities |
| CrmNote, CrmTask, CrmFollowUp | crm.notes, crm.tasks, crm.followups |
| CrmInteraction | crm.interactions |

### State machine

```
New -> Contacted -> Qualified -> ProfileCreated -> SubscriptionOffered -> Subscribed -> Active -> Converted
New -> Contacted -> Lost
```

## 9. Domain events

| Direction | Events |
|----|----|
| Publishes | LeadConverted, MeetingScheduled |
| Consumes | SubscriptionActivated, PaymentSucceeded |

## 10. Non-functional requirements

| ID | Requirement |
|----|----|
| NFR-13-01 | Overdue follow-ups visible on the dashboard. |
| NFR-13-02 | Availability 99.9% or better. |
| NFR-13-03 | API P95 under 500 ms for normal operations; search P95 under 1 s. |
| NFR-13-04 | Encryption in transit and at rest. |
| NFR-13-05 | Tenant isolation is mandatory: tenant context comes from the authenticated identity, never from a client-supplied tenantId. |
| NFR-13-06 | Every administrative and matchmaker action is audited (actor, tenant, action, entity, old and new value, IP, user agent, correlation id). |
| NFR-13-07 | Privacy is member-controlled and enforced on the server. |
| NFR-13-08 | DPDP Act (India) and applicable privacy obligations; soft delete is not legal erasure, so a separate anonymization workflow is required. |
| NFR-13-09 | WCAG-oriented accessibility; OWASP-oriented security. |
| NFR-13-10 | Logs, metrics and traces through OpenTelemetry. |
| NFR-13-11 | Works on phone, tablet and laptop, in browsers and as Android / iOS apps. |

## 11. Jira traceability

- SDLC epic: [SCRUM-104 EPIC-16: CRM & Matchmaker Operations](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-104) (Idea)
- Journey phases: [Phase 5 Connection](../../../docs/requirements/phase-5-connection.md), [Phase 6 Outcome](../../../docs/requirements/phase-6-outcome.md)

## 12. Open questions

- [ ] Lead sources at launch?
- [ ] WhatsApp Business integration for follow-ups?

## 13. Sources

- [Planning Business Model flow PHASE: 1](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278137) (local copy: `jira/confluence/1278137-planning-business-model-flow-phase-1.md`)
- [Planning Business Model flow PHASE: 2](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278162) (local copy: `jira/confluence/1278162-planning-business-model-flow-phase-2.md`)
