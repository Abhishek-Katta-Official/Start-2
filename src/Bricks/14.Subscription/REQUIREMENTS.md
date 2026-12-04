# Subscription - Requirements

**Brick:** 14.Subscription (Commerce)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `commerce`
**MVP:** Free, Basic, Premium plans with plan features and feature gates. Elite, Luxury, Ultra Luxury, add-ons and coupons in V1.
**Last updated:** 2026-12-04

## 1. Purpose

Control commercial access. Plans are configuration: Plan -> PlanFeature -> Feature, never "if plan == Premium" in code.

## 2. Actors

| Actor | Responsibility |
|----|----|
| Member | Buys and renews plans |
| Super Admin / Finance | Defines plans, prices, features, coupons |

## 3. Portal usage

| Portal | Usage |
|----|----|
| Public Portal | Compare and buy plans |
| Data Entry Portal | Sell bureau service packages |
| Metadata Portal | Plans, features, add-ons, coupons |

## 4. User stories

| ID | Story | Priority |
|----|----|----|
| US-14-01 | As a member, I want to compare plans and upgrade so that I get more visibility and communication. | P0 |
| US-14-02 | As a super admin, I want to configure which features each plan unlocks so that pricing changes need no release. | P0 |
| US-14-03 | As a member, I want a reminder before my plan expires. | P2 |

## 5. Acceptance criteria

**Feature gate**

- **Given** a member's plan lacks CONTACT_UNLOCK **when** they unlock a contact **then** they are shown the plans that include it.
- **Given** PaymentSucceeded is received **when** the subscription handler runs **then** the subscription becomes Active and features are enabled.

## 6. Functional requirements

| ID | Requirement |
|----|----|
| FR-14-01 | Tiers (configurable): Free (explore), Basic (search + limited interests), Premium (visibility + communication), Elite (priority recommendations), Luxury (matchmaker assistance), Ultra Luxury (dedicated relationship manager). |
| FR-14-02 | Features: CHAT_ENABLED, CONTACT_UNLOCK, ADVANCED_SEARCH, MATCHMAKER_ASSISTANCE, CONCIERGE_SERVICE, and limits (interests per day, contact unlocks, profile boosts). |
| FR-14-03 | Add-ons, coupons and discounts. |
| FR-14-04 | Feature-gate check used by every brick (cached). |
| FR-14-05 | Renewal, expiry, cancellation, grace period. |

## 7. Business rules

| ID | Rule |
|----|----|
| BR-14-01 | Every member has one active plan (Free by default) unless simultaneous subscriptions are allowed. |
| BR-14-02 | Activation happens only through PaymentSucceeded events. |
| BR-14-03 | Prices are configurable per tenant and branch if enabled. |

## 8. Domain model

**Aggregate root:** Subscription

| Entity | Table |
|----|----|
| Plan, PlanFeature | commerce.plans, commerce.plan_features |
| Subscription, SubscriptionFeature | commerce.subscriptions, commerce.subscription_features |
| Addon, SubscriptionAddon | commerce.addons, commerce.subscription_addons |
| Coupon, Discount | commerce.coupons, commerce.discounts |

### State machine

```
Pending -> Active -> Expiring -> Expired
Active -> Cancelled
```

## 9. Domain events

| Direction | Events |
|----|----|
| Publishes | SubscriptionCreated, SubscriptionActivated, SubscriptionExpired |
| Consumes | PaymentSucceeded, PaymentRefunded |

## 10. Non-functional requirements

| ID | Requirement |
|----|----|
| NFR-14-01 | Feature-gate checks cached in Redis, under 10 ms. |
| NFR-14-02 | Availability 99.9% or better. |
| NFR-14-03 | API P95 under 500 ms for normal operations; search P95 under 1 s. |
| NFR-14-04 | Encryption in transit and at rest. |
| NFR-14-05 | Tenant isolation is mandatory: tenant context comes from the authenticated identity, never from a client-supplied tenantId. |
| NFR-14-06 | Every administrative and matchmaker action is audited (actor, tenant, action, entity, old and new value, IP, user agent, correlation id). |
| NFR-14-07 | Privacy is member-controlled and enforced on the server. |
| NFR-14-08 | DPDP Act (India) and applicable privacy obligations; soft delete is not legal erasure, so a separate anonymization workflow is required. |
| NFR-14-09 | WCAG-oriented accessibility; OWASP-oriented security. |
| NFR-14-10 | Logs, metrics and traces through OpenTelemetry. |
| NFR-14-11 | Works on phone, tablet and laptop, in browsers and as Android / iOS apps. |

## 11. Jira traceability

- SDLC epic: [SCRUM-105 EPIC-17: Subscription & Payments](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-105) (Idea)
- Journey phases: [Phase 2 Matchmaking Path](../../../docs/requirements/phase-2-matchmaking-path.md), [Phase 4 Engagement](../../../docs/requirements/phase-4-engagement.md), [Phase 5 Connection](../../../docs/requirements/phase-5-connection.md), [Phase 7 Cross-cutting Platform](../../../docs/requirements/phase-7-cross-cutting-platform.md)

## 12. Open questions

- [ ] What exactly distinguishes Premium, Elite, Luxury and Ultra Luxury?
- [ ] Prices and durations per tier?
- [ ] Auto-renewal?
- [ ] Should premium members get higher ranking?

## 13. Sources

- [Planning Business Model flow PHASE: 1](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278137) (local copy: `jira/confluence/1278137-planning-business-model-flow-phase-1.md`)
- [Planning Business Model flow PHASE: 2](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278162) (local copy: `jira/confluence/1278162-planning-business-model-flow-phase-2.md`)
- [Start Project Master Prompt](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/360449) (local copy: `jira/confluence/360449-start-project-master-prompt.md`)
