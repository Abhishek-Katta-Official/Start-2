# Subscription brick: gaps

This file compares "14. Subscription" (`docs/specs/14-subscription.md`, stories SUB-01 to SUB-17, acceptance criteria SUB-001 to SUB-019) and the brick's `REQUIREMENTS.md` with the code in `src/Bricks/14.Subscription`.

Last reviewed: 2026-12-06. Overall coverage: about 50 % (catalogue versions, lifecycle core, payment-gated activation, entitlement decisions, cancellation, expiry, permissions and tests built; usage counters, upgrade/downgrade, renewal, trials, coupons and admin/member screens open).

## Decisions taken

| # | Decision | What the code does |
|---|----------|--------------------|
| 1 | Routes | `/api/subscriptions` (no `/api/v1`). Member routes under `/me`, staff routes under `/admin/*`, catalogue at `/plans` (anonymous). |
| 2 | Database | SQL Server schema `commerce`: `SubscriptionPlans` (one row per plan version), `PlanEntitlements`, `PlanSubscriptions`, `SubscriptionStatusHistory`, `SubscriptionOutboxMessages`, sequence `SubscriptionNumbers`. |
| 3 | Product | There is no separate `Product` entity: a plan code groups its versions (`Code` + `Version`). A product layer can be added when bundles are needed. |
| 4 | Money | `PriceMinorUnits` (long, paise) + ISO `Currency` + `TaxInclusive`; `PriceLabel` is derived (`PlanRules.LabelFor`). `null` price = "On request", not self-service. |
| 5 | Payment | Subscription never calls a gateway. It asks the Payment brick for an order through `SharedKernel/Payments/IPaymentOrderService` and activates only when Payment publishes a verified `PaymentSucceeded` (`SubscriptionPaymentSubscriber`), matching the amount and currency snapshot. Free plans activate at once with reason `free_plan`. |
| 6 | Entitlements | `IEntitlementReader` (SharedKernel `Subscriptions/`) returns `EntitlementDecision` (allowed, limit, reason, plan). Decisions come from the plan version stored on each active subscription, so publishing a new version never changes existing subscribers. `IFeatureGate` and `IMembershipTierReader` (now "any active subscription with a price above zero") sit on top. |
| 7 | Error codes | `subscription.<reason>` (`unknown_plan`, `price_on_request`, `bureau_required`, `invalid_branch`, `plan_published`, `invalid_transition`, `conflict`, `not_found`). |

## What exists today

| Area | Evidence |
|------|----------|
| Plan versions (SUB-01, SUB-02) | `SubscriptionPlan` Draft → Published → Retired; `Revise` only in Draft; publishing retires the previous published version; filtered unique index allows one published version per code. Admin: `GET /admin/plans/{code}/versions`, `POST /admin/plans`, `PUT /admin/plans/{id}/draft`, `POST /admin/plans/{id}/publish`. |
| Entitlements (SUB-03) | `PlanEntitlement` (feature code, optional limit, reset period); `EntitlementRules.Combine` merges active plans (unlimited beats limits, highest limit wins, zero = not allowed). `GET /me/entitlements`. |
| Subscription aggregate (SUB-04, SUB-06) | `PlanSubscription` with `SUB-000001` numbers, subscriber type, plan version id and number, price/currency/tax/duration snapshot, payment order id, cancel-at-period-end. Nine statuses with `SubscriptionLifecycle` transitions; every change writes `SubscriptionStatusHistory`. |
| Checkout (SUB-05) | `POST /me` → `PendingPayment` + payment order; activation on verified payment replaces the previous active plan of the same kind (`replaced_by_new_plan`). Failed or expired payment cancels the pending subscription. |
| Cancellation (SUB-10) | `POST /me/{id}/cancel` (now or at period end, reason), staff `POST /admin/{id}/cancel`. |
| Expiry | Hourly `SubscriptionExpiryRunner`: active past `EndsOn` → `Expired`, or `Cancelled` when cancellation was scheduled. |
| Events (SUB-15 partial) | Outbox → `ISubscriptionEventSubscriber`: `SubscriptionCreated`, `SubscriptionActivated`, `SubscriptionCancelled`, `SubscriptionExpired`, `EntitlementChanged`. No subscribers yet. |
| Bureau placement | `BureauPlacementGuard` checks the branch is active (`IBranchDirectory`). |
| Permissions | 16 `SUBSCRIPTION.*` codes; members get create/view/cancel, platform support gets admin view and audit. |
| Portal | Plans screen shows "Waiting for payment confirmation" and polls until active; "On request" plans show a contact note. |
| Tests | `tests/Matrimony.Subscription.Tests` (21). |
| Migration | `AddPlanVersionsAndLifecycle` backfills existing rows (numbers, plan version, price snapshot, `Archived` → `Cancelled`). |

## Gaps

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|--------------------|
| Usage counters | Missing | `EntitlementUsage` with reserve / commit / release and idempotent commit; move Interest daily limits and Shortlist sizes onto entitlements. | SUB-11; SUB-006, SUB-007, SUB-008 |
| Upgrade / downgrade | Missing | `SubscriptionChange`, server-side proration in minor units, downgrade remediation instead of silent loss (today a new plan simply replaces the old one when paid). | SUB-09; SUB-013, SUB-014 |
| Renewal and dunning | Missing | Auto-renew consent, renewal worker, `PastDue` / `GracePeriod` policy. | SUB-07, SUB-08; SUB-009, SUB-010, SUB-011 |
| Trial, pause, resume | Missing | Statuses exist; no endpoints or policy. | SUB-06, SUB-07 |
| Coupons | Missing | Coupon entity, limits, redemption. | SUB-12; SUB-015 |
| Matchmaker check | Partial | The branch is validated; the matchmaker id is not checked against that branch (no matchmaker directory yet). | SUB-017 |
| Tenant scope | Missing | Subscriptions are platform-wide; the staff list is platform-only for that reason. Tenant/branch subscribers and price overrides wait for tenant resolution. | SUB-017 |
| Screens | Missing | Metadata Portal plan editor (draft/publish), member "my subscription" page with history and cancel, Data Entry Portal sale of bureau packages. | SUB-13, SUB-14 |
| Notifications | Missing | Reminders and lifecycle messages through Notification. | SUB-15 |
| Reconciliation and caching | Missing | Reconciliation against Payment facts; entitlement cache through `ICacheStore`. | SUB-16; SUB-003 caching |
