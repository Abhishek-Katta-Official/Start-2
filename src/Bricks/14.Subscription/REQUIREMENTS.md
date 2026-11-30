# Subscription - Requirements

**Brick:** 14.Subscription (Commerce)
**Status:** Draft, derived from the platform diagram. Review and correct before implementation.
**Owner:** _TBD_
**Last updated:** 2026-11-30

## 1. Purpose

Sell plans (Free to Luxury) and bureau service subscriptions, and enforce feature gates across every brick.

## 2. Actors

- Member
- Bureau Admin
- Platform Admin

## 3. Portal usage

| Portal | Usage |
|--------|-------|
| Public Portal | Compare and buy plans |
| Data Entry Portal | Sell bureau service packages |
| Metadata Portal | Define plans, prices and feature gates |

## 4. User stories

| ID | Story |
|----|-------|
| US-14-01 | As a member, I want to compare plans and upgrade. |
| US-14-02 | As a platform admin, I want to define which features each plan unlocks. |
| US-14-03 | As a member, I want to be reminded before my plan expires. |

## 5. Functional requirements

| ID | Requirement |
|----|-------------|
| FR-14-01 | Plans with price, duration and feature limits (contact unlocks, interests per day, chat, profile boost). |
| FR-14-02 | Bureau service subscriptions for the assisted path. |
| FR-14-03 | Feature gate check API used by other bricks. |
| FR-14-04 | Upgrade, renew, expire; grace period. |
| FR-14-05 | Coupons and offers. |

## 6. Business rules

| ID | Rule |
|----|------|
| BR-14-01 | Every member has exactly one active plan (Free by default). |
| BR-14-02 | Plan changes take effect only after successful payment. |

## 7. Non-functional requirements

| ID | Requirement |
|----|-------------|
| NFR-14-01 | Feature gate checks are cached (Redis) and fast. |
| NFR-14-02 | Works on mobile, tablet and laptop screens, as web and as Android / iOS apps. |
| NFR-14-03 | Tenant isolation, audit logging and subscription feature gates apply to every operation. |

## 8. Data

- PlanSubscription: Id, MemberId, PlanCode, StartsOn, EndsOn, Status

## 9. Integration events

- Consumes `PaymentSucceeded`.
- Publishes `SubscriptionActivated`, `SubscriptionExpired`.

## 10. Acceptance criteria

_Add Given / When / Then scenarios per user story._

## 11. Open questions

- [ ] Plan names, prices and limits?
- [ ] Auto-renewal?
