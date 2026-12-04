# Payment - Requirements

**Brick:** 15.Payment (Commerce)
**Status:** Draft v2. Built from the Confluence planning pages; needs business review and sign-off.
**Database schema:** `payment`
**MVP:** Razorpay checkout, idempotent webhooks, invoices, refunds. Stripe and reconciliation dashboard in V1.
**Last updated:** 2026-12-04

## 1. Purpose

Take money safely and separately from Subscription: orders, transactions, attempts, webhooks, refunds, invoices and reconciliation. Razorpay is the primary gateway behind a provider interface so Stripe can be added later.

## 2. Actors

| Actor | Responsibility |
|----|----|
| Member | Pays |
| Branch staff | Records offline payments |
| Finance | Refunds and reconciliation |

## 3. Portal usage

| Portal | Usage |
|----|----|
| Public Portal | Checkout, history, invoices |
| Data Entry Portal | Offline (cash/UPI at branch) payments |
| Metadata Portal | Gateway settings, refunds, reconciliation |

## 4. User stories

| ID | Story | Priority |
|----|----|----|
| US-15-01 | As a member, I want to pay by UPI, card or net banking so that I can upgrade instantly. | P0 |
| US-15-02 | As a member, I want a GST invoice for each payment. | P1 |
| US-15-03 | As finance, I want daily reconciliation against the gateway so that no payment is missed. | P1 |

## 5. Acceptance criteria

**Idempotent webhook**

- **Given** the gateway sends the same payment.captured webhook twice **when** both are processed **then** only one transaction and one PaymentSucceeded event exist.
- **Given** a webhook signature is invalid **when** it is received **then** it is rejected and logged.

## 6. Functional requirements

| ID | Requirement |
|----|----|
| FR-15-01 | Orders and order items for plans and add-ons. |
| FR-15-02 | Gateway provider interface; Razorpay first, Stripe later. |
| FR-15-03 | Payment attempts and transactions. |
| FR-15-04 | Webhook verification, storage and idempotent handling. |
| FR-15-05 | Invoices with tax details; refunds (full and partial). |
| FR-15-06 | Offline payments with receipts. |
| FR-15-07 | Daily reconciliation records. |

## 7. Business rules

| ID | Rule |
|----|----|
| BR-15-01 | Never store card data. |
| BR-15-02 | Payment never writes subscription tables; it raises events. |
| BR-15-03 | Webhooks are idempotent and signature-verified. |

## 8. Domain model

**Aggregate root:** Order / Payment

| Entity | Table |
|----|----|
| Order, OrderItem | payment.orders, payment.order_items |
| Transaction | payment.transactions |
| PaymentAttempt | payment.payment_attempts |
| PaymentWebhook | payment.payment_webhooks |
| Refund | payment.refunds |
| Invoice | payment.invoices |
| ReconciliationRecord | payment.reconciliation_records |

### State machine

```
Created -> Initiated -> Pending -> Success | Failed | Cancelled
Success -> Refunded
```

## 9. Domain events

| Direction | Events |
|----|----|
| Publishes | PaymentInitiated, PaymentSucceeded, PaymentFailed, PaymentRefunded |
| Consumes | None |

## 10. Non-functional requirements

| ID | Requirement |
|----|----|
| NFR-15-01 | PCI-DSS scope kept minimal. |
| NFR-15-02 | Indexes on OrderId, GatewayTransactionId, Status. |
| NFR-15-03 | Availability 99.9% or better. |
| NFR-15-04 | API P95 under 500 ms for normal operations; search P95 under 1 s. |
| NFR-15-05 | Encryption in transit and at rest. |
| NFR-15-06 | Tenant isolation is mandatory: tenant context comes from the authenticated identity, never from a client-supplied tenantId. |
| NFR-15-07 | Every administrative and matchmaker action is audited (actor, tenant, action, entity, old and new value, IP, user agent, correlation id). |
| NFR-15-08 | Privacy is member-controlled and enforced on the server. |
| NFR-15-09 | DPDP Act (India) and applicable privacy obligations; soft delete is not legal erasure, so a separate anonymization workflow is required. |
| NFR-15-10 | WCAG-oriented accessibility; OWASP-oriented security. |
| NFR-15-11 | Logs, metrics and traces through OpenTelemetry. |
| NFR-15-12 | Works on phone, tablet and laptop, in browsers and as Android / iOS apps. |

## 11. Jira traceability

- SDLC epic: [SCRUM-105 EPIC-17: Subscription & Payments](https://kattaabhishekofficial.atlassian.net/browse/SCRUM-105) (Idea)

## 12. Open questions

- [ ] Launch country and currencies (international later)?
- [ ] GST details for invoices?

## 13. Sources

- [Planning Business Model flow PHASE: 1](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278137) (local copy: `jira/confluence/1278137-planning-business-model-flow-phase-1.md`)
- [Planning Business Model flow PHASE: 2](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/1278162) (local copy: `jira/confluence/1278162-planning-business-model-flow-phase-2.md`)
- [ChatGPT Prompt for Epic Creation](https://kattaabhishekofficial.atlassian.net/wiki/spaces/~7120209e95b6eea08241dca145306728421e97/pages/491521) (local copy: `jira/confluence/491521-chatgpt-prompt-for-epic-creation.md`)
