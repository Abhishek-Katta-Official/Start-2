# Payment brick: gaps

This file compares "15. Payment" ([docs/specs/15-payment.md](../specs/15-payment.md), with the common rules in [00-platform-baseline.md](../specs/00-platform-baseline.md)) and the brick's `REQUIREMENTS.md` with the code in `src/Bricks/15.Payment`. The spec's stories are PAY-01 to PAY-15 and its acceptance criteria PAY-001 to PAY-020.

Last reviewed: 2026-12-05.

Overall: the brick is still the generated scaffold. No spec entity, flow, rule, permission check, test or screen exists. Estimated coverage: about 3 percent (only the schema, the 7 projects, host wiring and a vendor socket shape exist). Money is not collected anywhere: Subscription activates paid plans without asking Payment.

## Decisions taken

| # | Decision | What the code does (or must do) |
|---|----------|---------------------------------|
| 1 | Stack | .NET 10 and SQL Server schema `payment` instead of .NET 8 and PostgreSQL (CLAUDE.md wins). `PaymentDbContext` already uses schema `payment`. |
| 2 | Routes | The spec's `/api/v1/payments/...` becomes `/api/payments/...` (orders, refunds, transactions, invoices, webhooks, admin). |
| 3 | Error codes | `payment.<reason>` through `BusinessRuleException` (for example `payment.amount_mismatch`, `payment.refund_exceeds_balance`) instead of upper-case codes. |
| 4 | Vendors | Razorpay and Stripe stay behind `IPaymentGateway` in `Matrimony.Integrations.Abstractions`; the brick never references a vendor SDK. `SimulatedPaymentGateway` is the development adapter. |
| 5 | Portals | Expo portals instead of React web: checkout and history in the Public Portal, offline receipts in the Data Entry Portal, refunds and reconciliation in the Metadata Portal. |
| 6 | Entity names | Spec names are kept (`PaymentOrder`, `PaymentAttempt`, `PaymentTransaction`, `Refund` as `PaymentRefund`, `PaymentWebhook`, `PaymentInvoice`, `PaymentReconciliation`, `PaymentAudit`); none equals the brick name. `REQUIREMENTS.md` still lists the older `Order` / `OrderItem` / `Invoice` / `ReconciliationRecord` model and the `Created -> Initiated -> Pending -> Success` state machine; it should be regenerated from the spec model. |
| 7 | Subscription handoff | Payment publishes `PaymentSucceeded` / `PaymentFailed` / `RefundSucceeded` through its outbox to a SharedKernel subscriber contract; Subscription consumes them. Payment never writes Subscription tables (BR-15-02, cross-module rule 8). |

## What exists today

| Area | Evidence |
|------|----------|
| Projects and host wiring | 7 projects under `src/Bricks/15.Payment/`; registered in `src/Host/Matrimony.Api/Composition/BrickServiceRegistration.cs`, `BrickEndpointMapping.cs` and `src/Host/Matrimony.Mcp/Composition/BrickToolRegistration.cs`. |
| Persistence | `Matrimony.Payment.Infrastructure/Persistence/PaymentDbContext.cs` (schema `payment`), one table `PaymentTransactions` with only `Status` (`Pending`/`Active`/`Archived`) and audit columns (`Persistence/Configurations/PaymentTransactionConfiguration.cs`, migration `20261130185619_InitialCreate`). Enum stored as string. |
| Placeholder entity | `Matrimony.Payment.Domain/Entities/PaymentTransaction.cs`: no amount, currency, order, attempt, gateway reference or type. `Create`, `Activate`, `Archive` only. |
| Placeholder service | `Matrimony.Payment.BusinessLogicServices/Services/PaymentTransactionService.cs`: create empty record, find, list all, count statistics. |
| Endpoints | `Matrimony.Payment.Api/Endpoints/PaymentEndpoints.cs`: `GET /api/payments`, `GET /api/payments/{id}`, `POST /api/payments`, `GET /api/payments/statistics`, **with no `RequireAuthorization`** and not one expression per endpoint. |
| MCP tools | `Matrimony.Payment.Mcp/Tools/PaymentTools.cs`: `payment_list`, `payment_find`, `payment_create`, `payment_calculate_statistics` over the placeholder. |
| Gateway socket | `src/BuildingBlocks/Matrimony.Integrations.Abstractions/Payments/IPaymentGateway.cs` (`CreateOrderAsync`, `ReadWebhook`, `RefundAsync`) with records `PaymentOrderRequest` (`AmountInPaise`, `Currency`, `CustomerPhone`), `PaymentOrder`, `PaymentWebhook` (`Payload`, `Signature`), `PaymentWebhookResult`, `PaymentRefundRequest`, `PaymentRefund`, enum `PaymentStatus` (`Created`, `Captured`, `Failed`, `Refunded`). Adapter `src/BuildingBlocks/Matrimony.Integrations/Payments/SimulatedPaymentGateway.cs`, selected by `Integrations:Payment = Simulated` in `IntegrationRegistration.cs`. **No brick calls this socket today.** |
| Permissions | Only `PAYMENT.REFUND.APPROVE` is seeded in `src/Bricks/01.Identity/Matrimony.Identity.Domain/Catalogue/PermissionCatalogue.cs`. |
| api-client | `'payments'` in `packages/api-client/src/types/BrickRoute.ts`; no `paymentsApi`, types or query keys. |
| Portals | No payment screen. `apps/public-portal/src/app/plans.tsx` and `components/bureau/SubscribeStep.tsx` say "Payment is simulated until Razorpay is connected"; `apps/data-entry-portal/src/constants/registrationSteps.ts` lists a "Package and payment" step that is never done. The Admin back office has `Refund` and `PaymentCorrection` case types (`19.Admin/.../BackOfficeCaseType.cs`) that are only tickets, not refunds. |
| Tests | No `tests/Matrimony.Payment.Tests` project. |

### How Subscription collects payment today

It does not. `POST /api/subscriptions/me` (`14.Subscription/Matrimony.Subscription.Api/Endpoints/SubscriptionEndpoints.cs`) calls `PlanSubscriptionService.SubscribeAsync`, which looks up the plan by code and calls `PlanSubscription.Activate(...)` immediately (`14.Subscription/.../Services/PlanSubscriptionService.cs`). Any signed-in member can activate any paid plan, including `ULTRA_LUXURY` and `BUREAU_SERVICE`, for free; `IMembershipTierReader` and `IFeatureGate` then grant paid entitlements. Prices are `int? PriceInRupees` on `SubscriptionPlan`, not minor units. This contradicts PAY-020, PAY-003, cross-module rule 8 and baseline rule 11.

## Coverage by spec section

| Spec section | Status | Notes |
|--------------|--------|-------|
| 15.1 Purpose (orchestrate collection, never store credentials) | Missing | Nothing is collected. No credentials are stored only because nothing is stored. |
| 15.2 `PaymentOrder` | Missing | No order, purpose, business reference, amounts, idempotency key, expiry or RowVersion. |
| 15.2 `PaymentAttempt` | Missing | |
| 15.2 `PaymentTransaction` (immutable fact) | Partial (name only) | `PaymentTransaction.cs` exists but has none of the spec fields and is mutable (`Activate`, `Archive`). Must be replaced. |
| 15.2 `Refund` | Missing | |
| 15.2 `PaymentWebhook` (unique provider/event id) | Missing | |
| 15.2 `PaymentInvoice` (immutable snapshot) | Missing | |
| 15.2 `PaymentReconciliation` | Missing | |
| 15.2 `PaymentAudit` | Missing | |
| 15.3 Payment flow steps 1-13 | Missing | No order request contract, validation, checkout session, webhook, server-to-server status fetch, outbox or consumer. |
| 15.4 Webhook security | Missing | No webhook endpoint. The socket's `ReadWebhook` returns only a signature flag, order id, payment id and status: no event id, merchant account, amount, currency or timestamp to validate. The simulated adapter always reports a valid signature. |
| 15.5 Refund rules, void, balance reservation | Missing | `IPaymentGateway.RefundAsync` exists; no void, capture or status fetch on the socket. |
| 15.5 Tax and invoice numbering | Missing | |
| 15.5 Currency and conversion | Missing | Socket names amounts `AmountInPaise` (INR-only naming). |
| 15.6 APIs | Missing | None of the 17 spec routes exist; only the placeholder CRUD. |
| 15.7 Permissions | Partial | 1 of 11 codes seeded (`PAYMENT.REFUND.APPROVE`), not used by any endpoint. |
| Domain events (`PaymentOrderCreated`, `PaymentSucceeded`, `PaymentFailed`, `RefundSucceeded`, `RefundFailed`, `InvoiceIssued`) | Missing | No outbox table, no SharedKernel event contracts. |
| REQUIREMENTS FR-15-06 offline payments with receipts | Missing | |
| Portals (checkout, history, invoices, offline, refunds, reconciliation) | Missing | |
| Unit tests | Missing | |

## Acceptance criteria

| ID | Criterion | Status |
|----|-----------|--------|
| PAY-001 | Same idempotency key returns same logical order | Missing |
| PAY-002 | Amount/currency server-validated | Missing (and Subscription takes no amount at all) |
| PAY-003 | Redirect cannot mark paid | Missing; today nothing needs to be paid |
| PAY-004 | Invalid webhook signature rejected | Missing; simulated adapter always valid |
| PAY-005 | Duplicate webhook creates no duplicate transaction/event | Missing |
| PAY-006 | Mismatched amount/currency quarantined | Missing |
| PAY-007 | Out-of-order event cannot regress captured state | Missing |
| PAY-008 | Success event only after verification | Missing |
| PAY-009 | Subscription consumes event idempotently | Missing (Subscription side too) |
| PAY-010 | Refund cannot exceed balance | Missing |
| PAY-011 | Concurrent refunds cannot over-refund | Missing |
| PAY-012 | Failed refund does not reduce refundable balance | Missing |
| PAY-013 | Invoice snapshot reproducible | Missing |
| PAY-014 | Minor-unit arithmetic and rounding | Missing; Subscription prices are whole rupees |
| PAY-015 | No sensitive payment credential stored | Holds trivially (nothing stored); no guard or test |
| PAY-016 | Reconciliation detects mismatch | Missing |
| PAY-017 | Gateway outage leaves retryable state | Missing |
| PAY-018 | Admin financial actions audited | Missing |
| PAY-019 | Tenant/customer scope enforced | Missing; placeholder endpoints are anonymous and list every record |
| PAY-020 | Failed payment never grants entitlement | **Violated in spirit**: entitlement is granted with no payment at all |

## Stories

| Story | Title | Status |
|-------|-------|--------|
| PAY-01 | Order model | Missing |
| PAY-02 | Gateway abstraction | Partial: socket and simulated adapter exist, but lack event id, amount, currency, merchant account, void/capture, status fetch and failure modes |
| PAY-03 | Checkout | Missing |
| PAY-04 | Webhook verification | Missing |
| PAY-05 | Webhook idempotency | Missing |
| PAY-06 | Transaction records | Missing (placeholder entity only) |
| PAY-07 | Subscription integration | Missing |
| PAY-08 | Refunds / void | Missing |
| PAY-09 | Invoices | Missing |
| PAY-10 | Tax | Missing |
| PAY-11 | Reconciliation | Missing |
| PAY-12 | Member history UI | Missing |
| PAY-13 | Admin console | Missing |
| PAY-14 | Secret / security | Partial: secrets kept out of appsettings by convention (`Integrations/README.md`); endpoints unauthenticated |
| PAY-15 | Financial failure tests | Missing |

## Gaps by priority

### P0 (no real money can be taken safely without these)

| Gap | Stories / acceptance |
|-----|----------------------|
| Replace the placeholder with `PaymentOrder` (minor units, ISO currency, purpose, business reference, payer, tenant, idempotency key unique per payer, expiry, RowVersion) and its state machine in `Domain/Rules`; remove or lock down the anonymous placeholder endpoints and MCP `payment_create`. | PAY-01, PAY-001, PAY-002, PAY-014, PAY-019 |
| Order request contract in SharedKernel (for example `IPaymentOrderRequester`) that Subscription calls with plan code, price snapshot and business reference; Payment validates amount and currency server-side. | PAY-01, PAY-07, PAY-002 |
| Extend `IPaymentGateway` (additively) with checkout session creation, verified webhook parsing returning provider event id, merchant account, order reference, amount, currency and timestamp, and server-to-server status fetch; make `SimulatedPaymentGateway` able to fail signatures and payments for tests. | PAY-02, PAY-03, PAY-004, PAY-017 |
| `PaymentAttempt`, immutable `PaymentTransaction` and `POST /api/payments/orders/{id}/checkout-session`, `GET /orders/{id}`, `GET /orders/{id}/status`, `POST /orders/{id}/cancel`; browser return never marks paid. | PAY-03, PAY-06, PAY-003 |
| `POST /api/payments/webhooks/{provider}` (anonymous, signature-verified), `PaymentWebhook` with unique provider/event id, duplicate/out-of-order handling, quarantine on mismatch, no full payload in logs. | PAY-04, PAY-05, PAY-004..PAY-008 |
| `PaymentOutboxMessages` in the same save, events `PaymentOrderCreated`, `PaymentSucceeded`, `PaymentFailed`, SharedKernel `IPaymentEventSubscriber`. | PAY-07, PAY-008 |
| Subscription: create subscriptions as pending payment for paid plans and activate only on `PaymentSucceeded`, idempotently (owned by the Subscription brick). | PAY-07, PAY-009, PAY-020 |
| Permissions `PAYMENT.ORDER.CREATE`, `PAYMENT.ORDER.VIEW.OWN`, `PAYMENT.TRANSACTION.VIEW` in the Identity catalogue (owned by Identity), and ownership and tenant checks in every service. | PAY-14, PAY-019 |
| Unit tests: idempotency, state transitions, amount validation, webhook duplicate and out-of-order, minor-unit arithmetic. | PAY-15 |

### P1

| Gap | Stories / acceptance |
|-----|----------------------|
| Refunds: `PaymentRefund` with reason, request/approve/reject policy, balance reservation under optimistic concurrency, failed refund releases reservation; `POST/GET /orders/{id}/refunds`, `GET /admin/refunds`, `POST /admin/refunds/{id}/approve|reject`; `RefundSucceeded` / `RefundFailed` events (Subscription decides consequence). | PAY-08, PAY-010..PAY-012 |
| Void of uncaptured authorisations, distinct from refund (socket method). | PAY-08 |
| Invoices: `PaymentInvoice` with immutable snapshot, sequential legal numbering per tenant, `GET /invoices`, `/invoices/{id}`, `/invoices/{id}/download` (document through `IFileStorage`), `InvoiceIssued`. | PAY-09, PAY-013, US-15-02 |
| Tax snapshot (rate, basis, inclusive or exclusive, GST jurisdiction) on order and invoice; open question on GST details. | PAY-10 |
| `PaymentAudit` for every admin and financial action (actor, target, safe old/new state, correlation id). | PAY-018 |
| Remaining permissions (`PAYMENT.INVOICE.VIEW.OWN`, `PAYMENT.REFUND.REQUEST`, `PAYMENT.REFUND.REJECT`, `PAYMENT.AUDIT.VIEW`, `PAYMENT.GATEWAY.CONFIGURE`). | PAY-14 |
| Public Portal: checkout from Plans and the bureau Subscribe step, payment status page, payment and invoice history (`paymentsApi`, `paymentKeys`). | PAY-12, US-15-01 |
| Order expiry job and retry of pending orders after gateway outage (`IBackgroundJobScheduler`). | PAY-017 |

### P2

| Gap | Stories / acceptance |
|-----|----------------------|
| Reconciliation: `PaymentReconciliation`, daily settlement import through the socket or file storage, mismatch detection, `GET /admin/reconciliation`, `POST /admin/reconciliation/{id}/resolve`, `PAYMENT.RECONCILIATION.*`. | PAY-11, PAY-016, US-15-03 |
| Metadata Portal finance console: refund queue, reconciliation, gateway settings view; link Admin back-office `Refund` / `PaymentCorrection` cases to real refunds. | PAY-13 |
| Data Entry Portal offline payments (cash or UPI at branch) with receipts, branch-scoped. | FR-15-06 |
| Currency conversion record (source, target, rate source, timestamp); Stripe adapter. | PAY-02 |
| Real Razorpay adapter project behind the socket with secrets from environment. | PAY-02, PAY-14 |
| API-level authorization, concurrency and failure-injection tests. | PAY-15 |

## Dependencies on other bricks

| Brick | What Payment needs | Status |
|-------|--------------------|--------|
| 14 Subscription | Stop activating paid plans directly; request a payment order and activate on `PaymentSucceeded`; price snapshots in minor units. | Not started; current code activates for free. |
| 01 Identity | Seed the 11 `PAYMENT.*` permissions and role grants. | 1 of 11 seeded. |
| 10 Tenant / JP7-06 | Real tenant resolution for scope checks and per-tenant invoice numbering. | `PlatformTenantContext` placeholder. |
| 18 Notification | Payment receipts and refund notices through `INotificationDispatcher`. | Socket exists. |
| 19 Admin | Back-office refund cases should call Payment, not track refunds themselves. | Ticket only. |
| Integrations (shared) | Additive socket extensions and a Razorpay adapter project. | Socket too thin. |

## Suggested implementation order

1. PAY-01, PAY-02: order and attempt model, state rules, extended socket, test project; secure or delete the placeholder endpoints.
2. PAY-03, PAY-06: checkout session, status and cancel endpoints; immutable transactions.
3. PAY-04, PAY-05: webhook endpoint, verification, idempotency, quarantine, outbox.
4. PAY-07: SharedKernel order and event contracts; Subscription switches paid plans to pending-until-paid (Subscription brick).
5. PAY-12: Public Portal checkout and history.
6. PAY-08, PAY-09, PAY-10: refunds and void, invoices, tax snapshot, audit.
7. PAY-11, PAY-13: reconciliation and the Metadata Portal finance console; offline payments.
8. PAY-14, PAY-15: real Razorpay adapter, security and failure tests.
