# 14. SUBSCRIPTION

Source: "Start Project System Requirements Baseline — Modules 09 to 20", version 1.0, 05 December 2026. Read [00-platform-baseline.md](00-platform-baseline.md) first for the common rules and the project adaptations.

```text
14.1 PURPOSE

Subscription owns product/plan catalogue, immutable plan versions,
subscriber subscriptions, renewals, trials, cancellation,
upgrades/downgrades and entitlement decisions. Payment owns money
movement and verified transaction facts.

Subscriber types may include MEMBER, TENANT and BRANCH. Product types
may include member plans, bureau plans, branch add-ons,
service/concierge packages and feature add-ons.

14.2 ENTITIES

Product: Id, ProductCode, Name, Description, ProductType, Audience,
Status (DRAFT, ACTIVE, RETIRED), TaxCategoryReference.

Plan: Id, ProductId, PlanCode, Name, BillingPeriod (ONE_TIME, WEEKLY,
MONTHLY, QUARTERLY, HALF_YEARLY, YEARLY, CUSTOM), Duration, Currency,
PriceMinorUnits, TaxInclusive, Status, Version, EffectiveFromUtc,
EffectiveToUtc, PublishedAtUtc.

PlanEntitlement: Id, PlanVersionId, FeatureCode, EntitlementType
(BOOLEAN, QUOTA, LIMIT, ENUM, CAPABILITY), ValueJson validated against
feature schema, ResetPeriod, OveragePolicy (BLOCK, CHARGE,
ALLOW_WITH_LIMIT, MANUAL_REVIEW).

Feature codes are stable API contracts, e.g. PROFILE_PHOTO_LIMIT,
INTERESTS_PER_PERIOD, CHAT_ENABLED, SEARCH_FILTER_LEVEL,
SHORTLIST_COUNT, SHORTLIST_ITEM_LIMIT, MATCHMAKER_ASSISTANCE,
BRANCH_COUNT, STAFF_SEATS, REPORTING_LEVEL.

Subscription: Id, SubscriptionNumber, SubscriberType, SubscriberId,
ProductId, PlanVersionId, Status (PENDING_PAYMENT, TRIALING, ACTIVE,
PAST_DUE, GRACE_PERIOD, PAUSED, CANCELLED, EXPIRED, SUSPENDED),
StartAtUtc, CurrentPeriodStartUtc, CurrentPeriodEndUtc, TrialStartAtUtc,
TrialEndAtUtc, CancelAtPeriodEnd, CancelledAtUtc, AutoRenew, Currency,
PriceSnapshot, TaxSnapshot, PaymentCustomerReference, RowVersion.

SubscriptionChange: Id, SubscriptionId, FromPlanVersionId,
ToPlanVersionId, ChangeType (UPGRADE, DOWNGRADE, RENEWAL, PAUSE, RESUME,
CANCEL), EffectiveAtUtc, ProrationPolicySnapshot, RequestedByUserId,
Status, PaymentReference.

SubscriptionInvoiceReference: SubscriptionId, PaymentInvoiceId,
BillingPeriod, AmountMinorUnits, Currency, Status. Payment owns invoice
details.

EntitlementUsage: SubscriberType, SubscriberId, FeatureCode,
PeriodStartUtc, PeriodEndUtc, UsedQuantity, ReservedQuantity,
RowVersion.

Coupon/Promotion: Code, discount type/value, eligibility, usage limits,
dates, scope, status, redemption records.

SubscriptionHistory: OldStatus, NewStatus, Actor, Source, Reason,
Timestamp.

14.3 ENTITLEMENT ENGINE

Feature modules call an entitlement decision contract or trusted
projection. Response: IsAllowed, FeatureCode, Limit, Used, Remaining,
ResetAtUtc, ReasonCode, EffectivePeriod, EntitlementVersion.

Rules: - Client cannot grant entitlement. - Fail closed for
security-sensitive features. - Enforce quotas atomically. - Use
reserve/commit/release for operations that can fail after reservation. -
Make usage counting point explicit: request acceptance, completion or
actual consumption. - Usage commit is idempotent. - Cache with bounded
TTL and invalidation events. - Do not use displayed plan name as
authorization.

14.4 LIFECYCLE

PENDING_PAYMENT -> ACTIVE after verified payment or approved zero-cost
activation. TRIALING -> ACTIVE on successful conversion. ACTIVE ->
PAST_DUE after failed renewal. PAST_DUE -> GRACE_PERIOD or SUSPENDED
according to policy. GRACE_PERIOD -> ACTIVE after payment, otherwise
SUSPENDED/EXPIRED. ACTIVE -> CANCELLED immediately or at period end.
ACTIVE -> PAUSED only if allowed. Non-renewing term -> EXPIRED at end.

Never activate paid entitlement from browser redirect alone.

14.5 UPGRADE/DOWNGRADE/CANCEL

-   Define immediate vs next-renewal effect.
-   Snapshot price, tax, discount and proration rules.
-   Calculate proration server-side using minor units and explicit
    rounding.
-   Collect through Payment.
-   Apply new plan only after required verified payment.
-   Failed upgrade must not grant new entitlement.
-   Downgrade must not silently delete data over new limits; define
    grace/read-only/remediation.
-   Cancellation records actor, reason, effective date and whether
    access continues to period end.
-   Auto-renew consent/terms are recorded.
-   Renewal workers are idempotent.
-   Dunning and grace rules are versioned.

14.6 APIS

Base: /api/v1/subscriptions GET /products; GET /plans; GET /plans/{id};
GET /plans/{id}/entitlements POST /; GET /mine; GET /{id} POST
/{id}/cancel; /pause; /resume; /upgrade; /downgrade; /renew GET
/{id}/history; GET /{id}/usage POST /entitlements/evaluate GET
/entitlements/{subscriberType}/{subscriberId} POST /usage/reserve;
/commit; /release Admin: POST /admin/products; POST /admin/plans; POST
/admin/plans/{id}/publish; PUT /admin/plans/{id}/draft; POST
/admin/promotions; GET /admin/subscriptions; GET /admin/reconciliation.

14.7 PERMISSIONS

SUBSCRIPTION.CATALOG.VIEW, SUBSCRIPTION.CREATE, SUBSCRIPTION.VIEW.OWN,
SUBSCRIPTION.VIEW.TENANT, SUBSCRIPTION.CANCEL, SUBSCRIPTION.UPGRADE,
SUBSCRIPTION.DOWNGRADE, SUBSCRIPTION.PAUSE, SUBSCRIPTION.RESUME,
SUBSCRIPTION.USAGE.VIEW, SUBSCRIPTION.PLAN.MANAGE,
SUBSCRIPTION.PLAN.PUBLISH, SUBSCRIPTION.PROMOTION.MANAGE,
SUBSCRIPTION.ADMIN.VIEW, SUBSCRIPTION.ADMIN.MANAGE,
SUBSCRIPTION.AUDIT.VIEW.

14.8 ACCEPTANCE/JIRA

SUB-001 published plan immutable. SUB-002 plan version preserves
existing price snapshot. SUB-003 paid activation requires verified
Payment success. SUB-004 entitlement decision deterministic. SUB-005
client cannot grant features. SUB-006 quota reservation prevents
concurrent overuse. SUB-007 failed operation can release reservation.
SUB-008 usage commit idempotent. SUB-009 renewal retry creates no
duplicate charge. SUB-010 failed payment changes lifecycle correctly.
SUB-011 grace policy consistent. SUB-012 cancellation effective date
explicit. SUB-013 upgrade does not grant before payment. SUB-014
downgrade does not silently delete data. SUB-015 coupon limit
concurrency-safe. SUB-016 currency uses minor units. SUB-017 subscriber
scope enforced. SUB-018 entitlement changes publish event. SUB-019
historical price/tax snapshots reproducible.

Stories: SUB-01 products/plans; SUB-02 immutable versions; SUB-03
entitlement engine; SUB-04 subscription creation; SUB-05 Payment
integration; SUB-06 lifecycle; SUB-07 trial/grace; SUB-08 renewal;
SUB-09 upgrade/downgrade/proration; SUB-10 cancellation; SUB-11 quota
counters; SUB-12 coupons; SUB-13 member/tenant UI; SUB-14 admin
catalogue; SUB-15 notifications; SUB-16 reconciliation/audit; SUB-17
concurrency tests.
```
