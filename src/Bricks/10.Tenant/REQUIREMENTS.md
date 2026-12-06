# Tenant - Requirements

**Brick:** 10.Tenant (Bureau Network)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `tenant`
**MVP:** Bureau tenants with lifecycle (Provisioning, Active, Suspended, ClosurePending, Closed), platform-only idempotent provisioning, hashed owner invitations, and tenant resolution from the signed-in identity that feeds the EF Core global query filters.
**Last updated:** 2026-12-06

## 1. Purpose

A tenant is a marriage bureau, franchise or partner company on the platform (or the platform itself for direct B2C). Tenants have their own staff, settings, branding and plans, and their data is isolated.

## 2. Actors

| Actor | Responsibility |
|----|----|
| Platform Admin | Creates, provisions, activates, suspends, reactivates and closes tenants |
| Tenant Admin | Views own tenant, invites users and manages own settings and branding |

## 3. Portal usage

| Portal | Usage |
|----|----|
| Public Portal | Bureau branding on assisted pages |
| Data Entry Portal | Tenant admin settings |
| Metadata Portal | Tenant creation, provisioning, activation, suspension, closure, invitations and audit |

## 4. User stories

| ID | Story | Priority |
|----|----|----|
| US-10-01 | As a platform admin, I want to create a bureau with a unique, immutable code and have it provisioned (owner invitation, default branch, readiness checks) idempotently so that retries never duplicate anything. | P0 |
| US-10-02 | As a platform admin, I want to activate a provisioned bureau only when it passes readiness checks. | P0 |
| US-10-03 | As a platform admin, I want to suspend a tenant that breaks the rules, keeping its data, so that its staff can no longer sign in or act. | P0 |
| US-10-04 | As a bureau owner, I want to accept my invitation so that I become the tenant administrator. | P1 |
| US-10-05 | As a tenant admin, I want my logo and colours on my members' pages. | P2 |

## 5. Acceptance criteria

**Tenant isolation**

- **Given** a Bureau A staff user is signed in **when** they send Bureau B's id in X-Tenant-Id or call a Bureau B tenant route **then** the request is refused (tenant.forbidden) and their scope stays Bureau A.
- **Given** a staff user has no tenant and no platform scope **when** they call any API **then** tenant-scoped queries return nothing instead of every tenant.
- **Given** a tenant is suspended **when** its staff try to sign in or use an existing session **then** sign-in is refused (identity.tenant_suspended) and the session ends.

**Provisioning and activation**

- **Given** a create request is retried with the same idempotency key **when** it is sent again **then** the same tenant is returned and no second branch, invitation or job is created.
- **Given** a tenant is still provisioning or has no owner **when** a platform admin activates it **then** activation is refused with tenant.not_ready and the missing checks.

## 6. Functional requirements

| ID | Requirement |
|----|----|
| FR-10-01 | Tenant types: Bureau, Franchise, Agency, Enterprise, Internal. |
| FR-10-02 | Create (platform only) with resumable provisioning; activate after readiness checks; suspend, reactivate, start and complete closure, each with reason, status history and audit. |
| FR-10-03 | Owner and staff invitations with hashed tokens, resend, revoke and accept (grants the tenant administrator role through Identity). |
| FR-10-04 | Resolve tenant from the authenticated identity (staff scope, optional authorised X-Tenant-Id); platform admins and members get explicit platform scope; apply EF Core global query filters. |
| FR-10-05 | Settings, branding and custom domains (later). |

## 7. Business rules

| ID | Rule |
|----|----|
| BR-10-01 | Every tenant-owned record carries TenantId; global records use TenantId = NULL. |
| BR-10-02 | Never trust a tenantId from the client: X-Tenant-Id is only a selection checked against the caller's scope. |
| BR-10-03 | UNIQUE(TenantCode); the code never changes. |
| BR-10-04 | A staff request without a resolvable tenant never widens to all tenants. |
| BR-10-05 | Suspension never deletes data. |
| BR-10-06 | Invitation tokens are stored only as SHA-256 hashes. |
| BR-10-07 | Start with shared database, shared schema and TenantId; database-per-tenant only for enterprise tenants later. |

## 8. Domain model

**Aggregate root:** BureauTenant

| Entity | Table |
|----|----|
| BureauTenant | tenant.BureauTenants |
| TenantStatusHistory | tenant.TenantStatusHistory |
| TenantAuditEntry | tenant.TenantAuditEntries |
| TenantProvisioningJob | tenant.TenantProvisioningJobs |
| TenantInvitation | tenant.TenantInvitations |
| TenantUser | tenant.TenantUsers |
| TenantOutboxMessage | tenant.TenantOutboxMessages |

### State machine

```
Provisioning -> Active -> Suspended -> Active; Provisioning/Active/Suspended -> ClosurePending -> Closed
```

## 9. Domain events

| Direction | Events |
|----|----|
| Publishes | TenantCreated, TenantActivated, TenantSuspended, TenantReactivated, TenantClosureRequested, TenantClosed, TenantUpdated |
| Consumes | None |

## 10. Non-functional requirements

| ID | Requirement |
|----|----|
| NFR-10-01 | Automated tests prove no cross-tenant data access (tenant substitution is refused). |
| NFR-10-02 | Lifecycle changes, outbox messages and audit are saved in one transaction. |
| NFR-10-03 | Availability 99.9% or better. |
| NFR-10-04 | API P95 under 500 ms for normal operations; search P95 under 1 s. |
| NFR-10-05 | Encryption in transit and at rest. |
| NFR-10-06 | Tenant isolation is mandatory: tenant context comes from the authenticated identity, never from a client-supplied tenantId. |
| NFR-10-07 | Every administrative and matchmaker action is audited (actor, tenant, action, entity, old and new value, IP, user agent, correlation id). |
| NFR-10-08 | Privacy is member-controlled and enforced on the server. |
| NFR-10-09 | DPDP Act (India) and applicable privacy obligations; soft delete is not legal erasure, so a separate anonymization workflow is required. |
| NFR-10-10 | WCAG-oriented accessibility; OWASP-oriented security. |
| NFR-10-11 | Logs, metrics and traces through OpenTelemetry. |
| NFR-10-12 | Works on phone, tablet and laptop, in browsers and as Android / iOS apps. |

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
