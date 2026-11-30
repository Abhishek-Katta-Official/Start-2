# Tenant - Requirements

**Brick:** 10.Tenant (Bureau Network)
**Status:** Draft, derived from the platform diagram. Review and correct before implementation.
**Owner:** _TBD_
**Last updated:** 2026-11-30

## 1. Purpose

Represent each marriage bureau as an isolated tenant with its own settings and branding.

## 2. Actors

- Platform Admin
- Bureau Admin

## 3. Portal usage

| Portal | Usage |
|--------|-------|
| Public Portal | Bureau branding on assisted pages |
| Data Entry Portal | Bureau admin manages own settings |
| Metadata Portal | Onboard, approve, suspend tenants |

## 4. User stories

| ID | Story |
|----|-------|
| US-10-01 | As a platform admin, I want to onboard a new bureau and approve it. |
| US-10-02 | As a bureau admin, I want my logo and colours on my members' pages. |
| US-10-03 | As a platform admin, I want to suspend a bureau that breaks the rules. |

## 5. Functional requirements

| ID | Requirement |
|----|-------------|
| FR-10-01 | Create, approve, suspend and close tenants. |
| FR-10-02 | Tenant settings: name, logo, colours, contact details, commission plan. |
| FR-10-03 | Resolve the tenant from the signed-in user's token (and optionally from a subdomain). |
| FR-10-04 | Tenant isolation: tenant-scoped data is never visible to another tenant. |

## 6. Business rules

| ID | Rule |
|----|------|
| BR-10-01 | Every tenant-owned entity implements `ITenantScoped`. |
| BR-10-02 | A suspended tenant's staff cannot sign in; its members stay visible on the public platform. |

## 7. Non-functional requirements

| ID | Requirement |
|----|-------------|
| NFR-10-01 | Tenant isolation covered by automated tests. |
| NFR-10-02 | Works on mobile, tablet and laptop screens, as web and as Android / iOS apps. |
| NFR-10-03 | Tenant isolation, audit logging and subscription feature gates apply to every operation. |

## 8. Data

- BureauTenant: Id, Name, Branding (JSONB), Status, ApprovedOn

## 9. Integration events

- Publishes `TenantApproved`, `TenantSuspended`.

## 10. Acceptance criteria

_Add Given / When / Then scenarios per user story._

## 11. Open questions

- [ ] Subdomain per tenant or shared domain?
- [ ] How are bureau commissions calculated?
