# Reporting & Analytics - Requirements

**Brick:** 20.Reporting (Trust & Platform)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `analytics`
**MVP:** Operational reports (members, subscriptions, revenue, interests, verification, CRM). Analytics pipeline later.
**Last updated:** 2026-12-02

## 1. Purpose

Operational reports and later analytics without overloading transactional tables: Transactional DB -> Events -> Analytics pipeline -> Reporting DB / warehouse -> Dashboards.

## 2. Actors

| Actor | Responsibility |
|----|----|
| Super Admin | Platform dashboards |
| Branch Admin | Branch reports |
| Finance | Revenue reports |

## 3. Portal usage

| Portal | Usage |
|----|----|
| Public Portal | Not used |
| Data Entry Portal | Branch and matchmaker reports |
| Metadata Portal | Platform dashboards and report definitions |

## 4. User stories

| ID | Story | Priority |
|----|----|----|
| US-20-01 | As a super admin, I want the funnel from registration to paid plan so that I can find drop-off. | P1 |
| US-20-02 | As a branch admin, I want matchmaker performance reports. | P2 |
| US-20-03 | As finance, I want revenue by plan, tenant and period, exportable to Excel. | P1 |

## 5. Acceptance criteria

**Tenant scope**

- **Given** a branch admin opens a report **when** it loads **then** only their tenant's data is included and personal data is masked.

## 6. Functional requirements

| ID | Requirement |
|----|----|
| FR-20-01 | Reports: members, subscriptions, revenue, matches, interests, verification, CRM, audit. |
| FR-20-02 | Dashboards for admin, branch, matchmaker and finance. |
| FR-20-03 | Scheduled reports by email; CSV / Excel export. |
| FR-20-04 | Reporting projections fed by domain events. |

## 7. Business rules

| ID | Rule |
|----|----|
| BR-20-01 | Bureau users only see their tenant. |
| BR-20-02 | Personal data aggregated or masked. |

## 8. Domain model

**Aggregate root:** ReportDefinition

| Entity | Table |
|----|----|
| ReportDefinition | analytics.report_definitions |
| ReportProjection | analytics.*_projections |

## 9. Domain events

| Direction | Events |
|----|----|
| Publishes | None |
| Consumes | all business events |

## 10. Non-functional requirements

| ID | Requirement |
|----|----|
| NFR-20-01 | Reports run on projections or a read replica. |
| NFR-20-02 | Availability 99.9% or better. |
| NFR-20-03 | API P95 under 500 ms for normal operations; search P95 under 1 s. |
| NFR-20-04 | Encryption in transit and at rest. |
| NFR-20-05 | Tenant isolation is mandatory: tenant context comes from the authenticated identity, never from a client-supplied tenantId. |
| NFR-20-06 | Every administrative and matchmaker action is audited (actor, tenant, action, entity, old and new value, IP, user agent, correlation id). |
| NFR-20-07 | Privacy is member-controlled and enforced on the server. |
| NFR-20-08 | DPDP Act (India) and applicable privacy obligations; soft delete is not legal erasure, so a separate anonymization workflow is required. |
| NFR-20-09 | WCAG-oriented accessibility; OWASP-oriented security. |
| NFR-20-10 | Logs, metrics and traces through OpenTelemetry. |
| NFR-20-11 | Works on phone, tablet and laptop, in browsers and as Android / iOS apps. |

## 11. Jira traceability

- SDLC epic: [SCRUM-106 EPIC-18: Administration & Reporting](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-106) (Idea)
- Journey phases: [Phase 6 Outcome](../../../docs/requirements/phase-6-outcome.md)

## 12. Open questions

- [ ] Most important launch KPIs?
- [ ] Power BI (or similar) instead of in-app dashboards?

## 13. Sources

- [Planning Business Model flow PHASE: 1](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278137) (local copy: `jira/confluence/1278137-planning-business-model-flow-phase-1.md`)
- [Planning Business Model flow PHASE: 2](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278162) (local copy: `jira/confluence/1278162-planning-business-model-flow-phase-2.md`)
