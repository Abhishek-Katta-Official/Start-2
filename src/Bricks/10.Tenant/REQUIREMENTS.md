# Tenant - Requirements

**Brick:** 10.Tenant (Bureau Network)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `tenant`
**MVP:** Platform and bureau tenants, settings, branding, isolation via TenantId and EF Core global query filters.
**Last updated:** 2026-11-30

## 1. Purpose

A tenant is a marriage bureau, franchise or partner company on the platform (or the platform itself for direct B2C). Tenants have their own staff, settings, branding and plans, and their data is isolated.

## 2. Actors

| Actor | Responsibility |
|----|----|
| Super Admin | Onboards, approves and suspends tenants |
| Tenant Admin | Manages own settings and branding |

## 3. Portal usage

| Portal | Usage |
|----|----|
| Public Portal | Bureau branding on assisted pages |
| Data Entry Portal | Tenant admin settings |
| Metadata Portal | Tenant onboarding, approval, suspension |

## 4. User stories

| ID | Story | Priority |
|----|----|----|
| US-10-01 | As a super admin, I want to onboard and approve a bureau so that it can operate on the platform. | P0 |
| US-10-02 | As a tenant admin, I want my logo and colours on my members' pages. | P2 |
| US-10-03 | As a super admin, I want to suspend a tenant that breaks the rules. | P1 |

## 5. Acceptance criteria

**Tenant isolation**

- **Given** a Bureau A staff user is signed in **when** they call any API with Bureau B's tenantId **then** the server ignores it and uses the tenant from their identity.
- **Given** a tenant is suspended **when** its staff try to sign in **then** sign-in is refused.

## 6. Functional requirements

| ID | Requirement |
|----|----|
| FR-10-01 | Tenant types: Platform, Bureau, Franchise, Partner. |
| FR-10-02 | Create, approve, activate, suspend, close. |
| FR-10-03 | Settings, branding and custom domains. |
| FR-10-04 | Tenant users and tenant-specific plans. |
| FR-10-05 | Resolve tenant from the authenticated identity (and domain); apply EF Core global query filters. |

## 7. Business rules

| ID | Rule |
|----|----|
| BR-10-01 | Every tenant-owned record carries TenantId; global records use TenantId = NULL. |
| BR-10-02 | Never trust a tenantId from the client. |
| BR-10-03 | UNIQUE(TenantCode). |
| BR-10-04 | Start with shared database, shared schema and TenantId; database-per-tenant only for enterprise tenants later. |

## 8. Domain model

**Aggregate root:** Tenant

| Entity | Table |
|----|----|
| Tenant | tenant.tenants |
| TenantSetting | tenant.tenant_settings |
| TenantDomain | tenant.tenant_domains |
| TenantUser | tenant.tenant_users |

### State machine

```
Draft -> PendingApproval -> Active -> Suspended -> Closed
```

## 9. Domain events

| Direction | Events |
|----|----|
| Publishes | TenantApproved, TenantSuspended |
| Consumes | None |

## 10. Non-functional requirements

| ID | Requirement |
|----|----|
| NFR-10-01 | Automated tests prove no cross-tenant data access. |
| NFR-10-02 | Availability 99.9% or better. |
| NFR-10-03 | API P95 under 500 ms for normal operations; search P95 under 1 s. |
| NFR-10-04 | Encryption in transit and at rest. |
| NFR-10-05 | Tenant isolation is mandatory: tenant context comes from the authenticated identity, never from a client-supplied tenantId. |
| NFR-10-06 | Every administrative and matchmaker action is audited (actor, tenant, action, entity, old and new value, IP, user agent, correlation id). |
| NFR-10-07 | Privacy is member-controlled and enforced on the server. |
| NFR-10-08 | DPDP Act (India) and applicable privacy obligations; soft delete is not legal erasure, so a separate anonymization workflow is required. |
| NFR-10-09 | WCAG-oriented accessibility; OWASP-oriented security. |
| NFR-10-10 | Logs, metrics and traces through OpenTelemetry. |
| NFR-10-11 | Works on phone, tablet and laptop, in browsers and as Android / iOS apps. |

## 11. Jira traceability

- SDLC epic: [SCRUM-99 EPIC-10: Multi-Tenant & Branch Management](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-99) (Idea)
- Journey phases: [Phase 2 Matchmaking Path](../../../docs/requirements/phase-2-matchmaking-path.md), [Phase 7 Cross-cutting Platform](../../../docs/requirements/phase-7-cross-cutting-platform.md)

## 12. Open questions

- [ ] Is the business B2C, B2B bureau SaaS, or both?
- [ ] Should plans be global, tenant-specific or both?
- [ ] How are bureaus charged: SaaS fee, commission, subscription or a mix?

## 13. Sources

- [Planning Business Model flow PHASE: 1](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278137) (local copy: `jira/confluence/1278137-planning-business-model-flow-phase-1.md`)
- [Planning Business Model flow PHASE: 2](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278162) (local copy: `jira/confluence/1278162-planning-business-model-flow-phase-2.md`)
