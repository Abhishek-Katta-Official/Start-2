# Payment brick: gaps

This file compares "15. Payment" ([docs/specs/15-payment.md](../specs/15-payment.md), with [00-platform-baseline.md](../specs/00-platform-baseline.md)) and the brick's `REQUIREMENTS.md` with the code in `src/Bricks/15.Payment`. Stories PAY-01 to PAY-15, acceptance PAY-001 to PAY-020.

Last reviewed: 2026-12-12. Overall coverage: about 60 % (orders, plug-in gateway checkout, webhook verification and idempotency, transactions, Subscription hand-off, expiry, tenant scope, refunds with second-person approval, offline payments, staff screens, permissions and tests built; invoices, tax, reconciliation, void and asynchronous refunds open).

## Decisions taken

| # | Decision | What the code does |
|---|----------|--------------------|
| 1 | Stack and routes | .NET 10, SQL Server schema `payment`, routes `/api/payments`. |
| 2 | Vendors | Gateways stay behind `IPaymentGateway` (`Matrimony.Integrations.Abstractions`); `SimulatedPaymentGateway` is the development adapter and captures at once. Razorpay plugs in as a new adapter. `PaymentWebhookResult` now carries an optional amount and currency so webhooks can be checked against the order. |
| 3 | Hand-off | Other bricks open orders through `SharedKernel/Payments/IPaymentOrderService` and learn the outcome only from `PaymentSucceeded` / `PaymentFailed` events (`IPaymentEventSubscriber`). Payment never writes another brick's tables. |
| 4 | Error codes | `payment.<reason>` (`invalid_amount`, `invalid_currency`, `invalid_order`, `invalid_transition`, `conflict`, `not_found`). |

## What exists today

| Area | Evidence |
|------|----------|
| Orders (PAY-01, PAY-03) | `PaymentOrder` (`PAY-000001` numbers from a sequence, purpose, business reference, payer, amount in minor units, currency, status, idempotency key, gateway references, 30-minute expiry). Same idempotency key returns the same order (PAY-001). |
| Gateway checkout (PAY-02) | `GatewayCheckout` calls `IPaymentGateway.CreateOrderAsync`; a server-side captured result is applied immediately. The browser is never trusted (PAY-003). |
| Webhooks (PAY-04, PAY-05) | `POST /api/payments/webhooks/{provider}` (anonymous, `X-Payment-Signature`): unknown provider rejected, signature checked by the adapter, each receipt stored (`PaymentWebhookReceipt`), duplicates skipped, unknown orders recorded as unmatched, amount/currency mismatch quarantined (PAY-004..PAY-006). |
| State safety (PAY-007) | Capture is idempotent; a late failure cannot undo a capture; a failed or expired order cannot be captured. |
| Transactions (PAY-06) | Immutable `PaymentTransaction` rows for every success and failure. |
| Events (PAY-07) | Outbox → `IPaymentEventSubscriber`; Subscription activates or cancels from them (PAY-008, PAY-009, PAY-020). |
| Expiry | `PaymentExpiryRunner` every 15 minutes: open orders past expiry become `Expired` and publish `PaymentFailed`. |
| Reads | `GET /orders/mine`, `GET /orders/{id}` (own, with transactions), staff `GET /admin/orders` (`PAYMENT.TRANSACTION.VIEW`, platform roles), `GET /statistics`. |
| Permissions | 13 `PAYMENT.*` codes in Identity; branch staff and matchmakers get view, offline record and refund request; branch and tenant admins also confirm and approve. |
| Tests | `tests/Matrimony.Payment.Tests` (29). |

## Gaps

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|--------------------|
| Real gateway | Partial | `Matrimony.Integrations.PaymentPlugin` (`Integrations:Payment` = `PaymentPlugin`) calls the separate Payment plug-in service (`repos/payment-gateway`: Razorpay primary, Cashfree failover, FAKE test provider): client-credentials token, order plus hosted checkout session, `Pay-Signature` webhook check (HMAC over id.timestamp.body, 5-minute replay window), refunds. Still open: server-to-server status fetch when a webhook is missed, and a live run against the plug-in in CI. | PAY-02, PAY-03 |
| Refunds and void | Partial | `PaymentRefund` with second-person approval, balance reservation, partial and full refunds, `RefundSucceeded` event and refund transactions are done. Missing: void of an uncaptured authorisation, refunds that the gateway answers asynchronously (`Submitted` stays until a `refund.processed` webhook is handled). | PAY-08; PAY-010..PAY-012 |
| Invoices and tax | Missing | `PaymentInvoice` with immutable snapshot, legal numbering, tax basis. | PAY-09, PAY-10; PAY-013 |
| Reconciliation | Missing | Settlement import and mismatch workflow. | PAY-11; PAY-016 |
| Gateway outage handling | Partial | A gateway exception leaves the order `Created`; expiry then fails it. No retry button yet. | PAY-017 |
| Audit | Partial | Transactions and webhook receipts are recorded; no admin action audit yet (no admin actions exist). | PAY-018 |
| Tenant scope | Done | Orders, refunds and offline payments carry `TenantId`/`BranchId` from the payer's placement; staff lists, reviews and statistics are limited to the staff scope. Orders created before this change have no tenant and are visible to platform staff only. | PAY-019 |
| Offline payments | Done | `OfflinePayment` recorded by branch staff (`PAYMENT.OFFLINE.RECORD`) on an open order, confirmed or rejected by another person (`PAYMENT.OFFLINE.CONFIRM`). | Project addition |
| Screens | Partial | Public Portal: Checkout, Payment status (return page, polls until final) and Payment history. Metadata Portal: Payments (orders, statistics, order review) and Gateway (provider, webhook URL, webhook receipts) over `GET /api/payments/admin/orders/{id}`, `/admin/webhooks`, `/admin/gateway` (`PAYMENT.TRANSACTION.VIEW`). Data Entry Portal: Payments (awaiting payment, record offline payment, offline to confirm, refunds to approve, request refund). Still missing: invoice screens, member refund request in the Public Portal. | PAY-12, PAY-13 |
