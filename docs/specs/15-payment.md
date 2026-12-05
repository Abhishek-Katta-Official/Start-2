# 15. PAYMENT

Source: "Start Project System Requirements Baseline — Modules 09 to 20", version 1.0, 05 December 2026. Read [00-platform-baseline.md](00-platform-baseline.md) first for the common rules and the project adaptations.

```text
15.1 PURPOSE

Payment orchestrates collection, authorization, capture, void, refund,
invoices and gateway reconciliation. It provides verified financial
outcomes to Subscription and other authorized modules.

Payment does not define product entitlements. Never store raw card
number, CVV, UPI PIN, net-banking password or gateway secrets. Use a
PCI-compliant gateway/tokenized checkout.

15.2 ENTITIES

PaymentOrder: Id, OrderNumber, PayerType, PayerId, TenantId, Purpose
(SUBSCRIPTION, RENEWAL, UPGRADE, SERVICE, OTHER),
BusinessReferenceType/Id, AmountMinorUnits, Currency, TaxMinorUnits,
DiscountMinorUnits, TotalMinorUnits, Status (CREATED, PENDING,
AUTHORIZED, CAPTURED, FAILED, CANCELLED, EXPIRED, PARTIALLY_REFUNDED,
REFUNDED), IdempotencyKey, ExpiresAtUtc, CreatedAtUtc, RowVersion.

PaymentAttempt: Id, PaymentOrderId, GatewayProvider,
GatewayMerchantAccount, GatewayOrderReference, GatewayPaymentReference,
MethodType (CARD, UPI, NET_BANKING, WALLET, BANK_TRANSFER, OTHER),
Status (INITIATED, PENDING, AUTHORIZED, CAPTURED, FAILED, ABANDONED),
AmountMinorUnits, Currency, GatewayResponseCode safe subset,
FailureCode, timestamps, IdempotencyKey.

PaymentTransaction: Id, PaymentAttemptId, TransactionType (AUTHORIZE,
CAPTURE, SALE, VOID, REFUND), GatewayTransactionReference,
AmountMinorUnits, Currency, Status, OccurredAtUtc. Immutable transaction
fact.

Refund: Id, PaymentOrderId, PaymentTransactionId, RefundNumber,
AmountMinorUnits, Currency, ReasonCode, RequestedByUserId, Status
(REQUESTED, APPROVED, SUBMITTED, SUCCEEDED, FAILED, CANCELLED),
GatewayRefundReference, timestamps.

PaymentWebhook: Id, GatewayProvider, GatewayEventId, ReceivedAtUtc,
SignatureValid, ProcessingStatus (RECEIVED, VERIFIED, PROCESSED,
DUPLICATE, REJECTED, FAILED), SecurePayloadReference, ProcessedAtUtc,
FailureCode. Unique provider/event ID.

PaymentInvoice: Id, InvoiceNumber, PayerType, PayerId, OrderId,
Currency, SubtotalMinorUnits, TaxMinorUnits, DiscountMinorUnits,
TotalMinorUnits, Status (DRAFT, ISSUED, PAID, PARTIALLY_PAID, VOID,
CREDITED), IssuedAtUtc, DueAtUtc, PaidAtUtc, immutable invoice snapshot.

PaymentReconciliation: Id, GatewayProvider, SettlementDate, Currency,
ExpectedAmountMinorUnits, ActualAmountMinorUnits, DifferenceMinorUnits,
Status (OPEN, MATCHED, MISMATCHED, RESOLVED), FileReference,
operator/timestamps.

PaymentAudit: Actor, action, target, safe old/new state, timestamp,
correlation. Never store full payment credentials.

15.3 PAYMENT FLOW

1.  Calling module requests PaymentOrder with business reference and
    amount snapshot.
2.  Payment validates amount, currency, purpose and idempotency.
3.  Create order/attempt.
4.  Create gateway checkout session server-side.
5.  Return approved checkout details.
6.  Customer completes gateway flow.
7.  Receive provider webhook.
8.  Verify signature, event ID, merchant account, order reference,
    amount and currency.
9.  Fetch provider status server-to-server where required.
10. Persist verified transaction outcome.
11. Publish PaymentSucceeded/PaymentFailed through outbox.
12. Subscription consumes event idempotently.
13. Reconcile gateway settlement.

Browser redirect is never proof of payment.

15.4 WEBHOOK SECURITY

-   Verify provider signature and timestamp/replay window where
    supported.
-   Validate merchant account/environment.
-   Validate order, amount and currency.
-   Unique provider event ID.
-   Handle duplicate, delayed and out-of-order events.
-   Reject impossible state transitions.
-   Quarantine mismatches for investigation.
-   Do not log secrets or full sensitive payload.
-   Webhook processing is idempotent.

15.5 REFUND/TAX/CURRENCY

-   Refund requires permission, reason and approval policy.
-   Successful refunds cannot exceed captured amount minus previous
    successful refunds.
-   Concurrency-safe balance reservation.
-   Partial/full refunds only where provider supports them.
-   Refund does not automatically cancel Subscription; Subscription
    policy decides entitlement consequence.
-   Void is distinct from refund and applies to eligible uncaptured
    authorization.
-   Tax rate/basis and price are snapshotted.
-   Define tax-inclusive/exclusive treatment and jurisdiction rules with
    finance/legal review.
-   Invoice numbering follows applicable legal rules.
-   Currency conversion stores source currency, target, rate source and
    timestamp.

15.6 APIS

Base: /api/v1/payments POST /orders; GET /orders/{id}; POST
/orders/{id}/checkout-session; GET /orders/{id}/status; POST
/orders/{id}/cancel POST /orders/{id}/refunds; GET /orders/{id}/refunds
GET /transactions/{id} GET /invoices; GET /invoices/{id}; GET
/invoices/{id}/download POST /webhooks/{provider} GET
/admin/reconciliation; POST /admin/reconciliation/{id}/resolve GET
/admin/refunds; POST /admin/refunds/{id}/approve; /reject

15.7 PERMISSIONS

PAYMENT.ORDER.CREATE, PAYMENT.ORDER.VIEW.OWN, PAYMENT.INVOICE.VIEW.OWN,
PAYMENT.REFUND.REQUEST, PAYMENT.REFUND.APPROVE, PAYMENT.REFUND.REJECT,
PAYMENT.TRANSACTION.VIEW, PAYMENT.RECONCILIATION.VIEW,
PAYMENT.RECONCILIATION.MANAGE, PAYMENT.GATEWAY.CONFIGURE,
PAYMENT.AUDIT.VIEW.

15.8 ACCEPTANCE/JIRA

PAY-001 same idempotency key returns same logical order. PAY-002
amount/currency server-validated. PAY-003 redirect cannot mark paid.
PAY-004 invalid webhook signature rejected. PAY-005 duplicate webhook
creates no duplicate transaction/event. PAY-006 mismatched
amount/currency quarantined. PAY-007 out-of-order event cannot regress
captured state. PAY-008 success event only after verification. PAY-009
Subscription consumes event idempotently. PAY-010 refund cannot exceed
balance. PAY-011 concurrent refunds cannot over-refund. PAY-012 failed
refund does not reduce successful refundable balance. PAY-013 invoice
snapshot reproducible. PAY-014 minor-unit arithmetic and rounding.
PAY-015 no sensitive payment credential stored. PAY-016 reconciliation
detects mismatch. PAY-017 gateway outage leaves retryable state. PAY-018
admin financial actions audited. PAY-019 tenant/customer scope enforced.
PAY-020 failed payment never grants entitlement.

Stories: PAY-01 order model; PAY-02 gateway abstraction; PAY-03
checkout; PAY-04 webhook verification; PAY-05 webhook idempotency;
PAY-06 transaction records; PAY-07 Subscription integration; PAY-08
refunds/void; PAY-09 invoices; PAY-10 tax; PAY-11 reconciliation; PAY-12
member history UI; PAY-13 admin console; PAY-14 secret/security; PAY-15
financial failure tests.
```
