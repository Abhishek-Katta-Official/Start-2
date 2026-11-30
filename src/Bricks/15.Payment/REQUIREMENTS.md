# Payment - Requirements

**Brick:** 15.Payment (Commerce)
**Status:** Draft, derived from the platform diagram. Review and correct before implementation.
**Owner:** _TBD_
**Last updated:** 2026-11-30

## 1. Purpose

Take payments through Razorpay (India) and Stripe (international), and issue invoices and refunds.

## 2. Actors

- Member
- Bureau Admin
- Finance / Platform Admin

## 3. Portal usage

| Portal | Usage |
|--------|-------|
| Public Portal | Checkout, payment history, invoices |
| Data Entry Portal | Record offline (cash) payments at branches |
| Metadata Portal | Gateway settings, refunds, reconciliation |

## 4. User stories

| ID | Story |
|----|-------|
| US-15-01 | As a member, I want to pay by UPI, card or net banking. |
| US-15-02 | As a member, I want a GST invoice for my payment. |
| US-15-03 | As a bureau admin, I want to record a cash payment at the branch. |

## 5. Functional requirements

| ID | Requirement |
|----|-------------|
| FR-15-01 | Create orders and redirect to the gateway; verify via webhooks. |
| FR-15-02 | Store transaction status: Created, Succeeded, Failed, Refunded. |
| FR-15-03 | Generate invoices with tax details. |
| FR-15-04 | Full and partial refunds. |
| FR-15-05 | Record offline payments with a receipt. |

## 6. Business rules

| ID | Rule |
|----|------|
| BR-15-01 | Never store card details; rely on the gateway. |
| BR-15-02 | Webhooks are verified by signature and handled idempotently. |

## 7. Non-functional requirements

| ID | Requirement |
|----|-------------|
| NFR-15-01 | PCI-DSS scope kept minimal. |
| NFR-15-02 | Daily reconciliation job. |
| NFR-15-03 | Works on mobile, tablet and laptop screens, as web and as Android / iOS apps. |
| NFR-15-04 | Tenant isolation, audit logging and subscription feature gates apply to every operation. |

## 8. Data

- PaymentTransaction: Id, MemberId, Amount, Currency, Gateway, GatewayReference, Status

## 9. Integration events

- Publishes `PaymentSucceeded`, `PaymentFailed`, `PaymentRefunded`.

## 10. Acceptance criteria

_Add Given / When / Then scenarios per user story._

## 11. Open questions

- [ ] Which countries and currencies at launch?
- [ ] GST details for invoices?
