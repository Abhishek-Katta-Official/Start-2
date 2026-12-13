# Administration - Requirements

**Brick:** 19.Admin (Trust & Platform)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `admin`
**MVP:** Users, roles, permissions, verification queue, configuration, master data, feature flags, audit log.
**Last updated:** 2026-12-13

## 1. Purpose

Back office for the platform team, delivered mainly through the Metadata Portal: users, roles, permissions, verification queue, tenants, branches, plans, payments, configuration, feature flags, master data (lookup values) and audit.

## 2. Actors

| Actor | Responsibility |
|----|----|
| Super Admin | Configures the platform |
| Support Agent | Helps members |
| Finance | Payments and refunds |

## 3. Portal usage

| Portal | Usage |
|----|----|
| Public Portal | Not used |
| Data Entry Portal | Support tools |
| Metadata Portal | Main home: configuration, master data, feature flags, roles, audit |

## 4. User stories

| ID | Story | Priority |
|----|----|----|
| US-19-01 | As a super admin, I want to manage master data (religions, castes, languages, education, occupations, locations) so that forms and filters stay consistent. | P0 |
| US-19-02 | As a super admin, I want feature flags so that features can be enabled per tenant without a release. | P1 |
| US-19-03 | As a super admin, I want an audit log of every administrative change. | P0 |
| US-19-04 | As a platform admin or bureau admin, I want to choose the Public Portal experience (Royal, Premium or Classic) as a platform default with tenant and optional branch overrides, preview it and have members see it without a release (BL-18-15 to BL-18-17, docs/specs/experiences.md). | P0 |

## 5. Acceptance criteria

**Audit**

- **Given** a matchmaker changes a profile's visibility from Private to Members Only **when** the change is saved **then** an audit entry records actor, tenant, old and new value, IP, user agent and correlation id.

## 6. Functional requirements

| ID | Requirement |
|----|----|
| FR-19-01 | User, role and permission management (RBAC + policy-based). |
| FR-19-02 | Configuration and feature flags (global and per tenant). |
| FR-19-03 | Lookup values / master data. |
| FR-19-04 | Verification queue access. |
| FR-19-05 | Audit log search and export. |

## 7. Business rules

| ID | Rule |
|----|----|
| BR-19-01 | Never check role names in code; use permissions and policies. |
| BR-19-02 | Support agents cannot see ID documents or payment details. |
| BR-19-03 | Audit log is append-only. |
| BR-19-04 | Experience resolution: preview token, branch override (only when the tenant allows it), tenant override, platform default, then royal; tenant and branch come from IMemberPlacementReader on the server; there is no per-member experience (admin.experience_*). |

## 8. Domain model

**Aggregate root:** Configuration

| Entity | Table |
|----|----|
| AdminUser | admin.admin_users |
| Configuration | admin.configurations |
| FeatureFlag | admin.feature_flags |
| LookupValue | admin.lookup_values |
| AuditLog | audit.audit_logs |

## 9. Domain events

| Direction | Events |
|----|----|
| Publishes | ConfigurationChanged, FeatureFlagChanged |
| Consumes | all auditable events |

## 10. Non-functional requirements

| ID | Requirement |
|----|----|
| NFR-19-01 | Configuration changes take effect within 1 minute (cache invalidation). |
| NFR-19-02 | Availability 99.9% or better. |
| NFR-19-03 | API P95 under 500 ms for normal operations; search P95 under 1 s. |
| NFR-19-04 | Encryption in transit and at rest. |
| NFR-19-05 | Tenant isolation is mandatory: tenant context comes from the authenticated identity, never from a client-supplied tenantId. |
| NFR-19-06 | Every administrative and matchmaker action is audited (actor, tenant, action, entity, old and new value, IP, user agent, correlation id). |
| NFR-19-07 | Privacy is member-controlled and enforced on the server. |
| NFR-19-08 | DPDP Act (India) and applicable privacy obligations; soft delete is not legal erasure, so a separate anonymization workflow is required. |
| NFR-19-09 | WCAG-oriented accessibility; OWASP-oriented security. |
| NFR-19-10 | Logs, metrics and traces through OpenTelemetry. |
| NFR-19-11 | Works on phone, tablet and laptop, in browsers and as Android / iOS apps. |

## 11. Jira traceability

- SDLC epic: [SCRUM-106 EPIC-18: Administration & Reporting](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-106) (Idea)
- Journey phases: [Phase 7 Cross-cutting Platform](../../../docs/requirements/phase-7-cross-cutting-platform.md)
- Interest master data story: [SCRUM-35](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-35)

## 12. Open questions

- [ ] Audit log retention period?
- [ ] Who can approve tenant-level configuration?

## 13. Sources

- [Planning Business Model flow PHASE: 1](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278137) (local copy: `jira/confluence/1278137-planning-business-model-flow-phase-1.md`)
- [Planning Business Model flow PHASE: 2](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278162) (local copy: `jira/confluence/1278162-planning-business-model-flow-phase-2.md`)
