# Subscription brick: gaps

This file compares "14. Subscription" in the Requirements Baseline (`docs/specs/14-subscription.md`, stories SUB-01 to SUB-17, acceptance criteria SUB-001 to SUB-019) and the brick's `REQUIREMENTS.md` with the code in `src/Bricks/14.Subscription`. Only the Journey Phase 2 slice is built: a seeded plan catalogue, a one-call "subscribe" that activates at once, and a feature-gate check. Overall coverage of the spec is roughly 10 %.

Last reviewed: 2026-12-05.

## Decisions taken

| # | Decision | What the code does |
|---|----------|--------------------|
| 1 | Routes | The spec uses `/api/v1/subscriptions`. The project has no versioned routes; the endpoints live under `/api/subscriptions` (`/plans`, `/me`, `/`, `/statistics`). |
| 2 | Database | SQL Server, schema `commerce` (spec: PostgreSQL). Tables `commerce.SubscriptionPlans` and `commerce.PlanSubscriptions`. |
| 3 | Cross-brick access | Other bricks read entitlements only through SharedKernel contracts: `IFeatureGate` (`SubscriptionFeatureGate`, used by Search's `SearchFeatureGuard`) and `IMembershipTierReader` (`SubscriptionMembershipTierReader`, used by Interest, Shortlist and the Member Onboarding system). |
| 4 | Payment | Planned to go through the Payment brick (15) and the `IPaymentGateway` socket. Today neither is called (see P0 gaps). |
| 5 | Error codes | `subscription.<reason>` through `BusinessRuleException` (`subscription.unknown_plan`, `subscription.bureau_required`). |

## What exists today

| Area | Status | Evidence |
|------|--------|----------|
| Plan catalogue (read) | Partial | `SubscriptionPlan` (`Domain/Entities/SubscriptionPlan.cs`) holds code, name, tagline, `PriceLabel` string, `PriceInRupees` (`int?`), `Kind` (MembershipPlan / BureauService), `DurationDays`, display `Features` and `FeatureCodes` as primitive collections. Seven plans seeded in `Infrastructure/Persistence/Seeds/SubscriptionPlanSeed.cs` (FREE … ULTRA_LUXURY, BUREAU_SERVICE). No Product, no versions, no admin editing. |
| Subscription record | Partial | `PlanSubscription` (`Domain/Entities/PlanSubscription.cs`): `OwnerUserId`, `PlanCode`, `Kind`, `BranchId`, `MatchmakerId`, `Status` (Pending / Active / Archived; Pending is never used), `StartsOn`, `EndsOn`. No subscription number, subscriber type, plan version, price/tax snapshot, auto-renew, trial or cancel fields, no `RowVersion`. |
| Subscribe | Partial | `PlanSubscriptionService.SubscribeAsync` archives the active subscription of the same kind (`SubscriptionRepositoryExtensions.ReplaceKind`) and adds an `Active` one immediately (`PlanSubscription.Activate`). No payment step. |
| Expiry | Partial | `PlanSubscription.IsActiveOn` treats a subscription past `EndsOn` as inactive at read time. Status stays `Active` in the table; no expiry job, no event. |
| Feature gate | Partial | `SubscriptionFeatureGate` (`BusinessLogicServices/Services/SubscriptionFeatureGate.cs`) answers a boolean from the active plans' `FeatureCodes`; codes in `SharedKernel/FeatureCodes.cs` (6 codes). Only Search calls it (`ADVANCED_SEARCH`). No limits, usage, reasons or caching. |
| Paid tier check | Partial | `SubscriptionMembershipTierReader.HasPaidPlanAsync`: any active plan whose code is not `FREE`. Interest and Shortlist derive limits from this boolean instead of plan entitlements. |
| REST | Partial | `Api/Endpoints/SubscriptionEndpoints.cs`: `GET /plans` (anonymous), `GET /me` and `POST /me` (SignedIn), `GET /` (Staff), `GET /statistics` (no authorization). |
| MCP | Partial | `Mcp/Tools/SubscriptionTools.cs`: `subscription_list_plans`, `subscription_list`, `subscription_find_for_user`, `subscription_calculate_statistics` (all read-only). |
| api-client | Partial | `packages/api-client/src/apis/subscriptionsApi.ts`: `listPlans`, `readMine`, `subscribe`. |
| Public Portal | Partial | `apps/public-portal/src/app/plans.tsx` + `hooks/usePlans.ts` (compare and "subscribe", notice says payment is simulated); `app/bureau.tsx` + `hooks/useBureauSubscription.ts` + `components/bureau/SubscribeStep.tsx` subscribe to BUREAU_SERVICE then call `membersApi.assignBureau`. The "My memberships" screens (`app/memberships/*`) belong to the Member brick (managed members), not to subscriptions; there is no "my subscription" screen with history, cancel or renew. |
| Metadata Portal | Partial | `apps/metadata-portal/src/app/plans.tsx` lists plans read-only (`PlanCard`); nothing can be created, edited or published. |
| Data Entry Portal | Missing | No subscription screens (selling bureau packages for walk-ins is not possible). |
| Tests | Missing | No `tests/Matrimony.Subscription.Tests` project. |
| README | Partial | `README.md` lists `GET /{id}`, `POST /` and `subscription_create`, which do not exist; the real routes are `/me` and `/plans`. |

## Risky contradictions in the current code

1. **Activation without verified payment (SUB-003, SUB-013, BR-14-02).** `POST /api/subscriptions/me` creates an `Active` paid subscription in one call. `IPaymentGateway` / `SimulatedPaymentGateway` is registered but never called by this brick, and the Payment brick (`src/Bricks/15.Payment`) is a skeleton (`PaymentTransaction` has only a `Status`). Any signed-in user, including staff, gets every paid feature for free.
2. **"On request" plan is self-service.** `ULTRA_LUXURY` has `PriceInRupees = null` and "On request" pricing, yet `SubscribeAsync` activates it like any other plan.
3. **Money is not in minor units (SUB-016).** Prices are stored as `int` whole rupees (`PriceInRupees`, migration `20261130202041_JourneyPhases1And2`) plus a display string `PriceLabel` with a hard-coded `₹`. It is not `decimal` or floating point, but there is no `PriceMinorUnits`, no `Currency` column and no tax fields, and nothing is snapshotted on the subscription (SUB-002, SUB-019).
4. **Silent immediate downgrade (SUB-012, SUB-014).** Subscribing to FREE (or any cheaper plan) archives the current paid plan at once, with no confirmation, proration, period-end option or data-over-limit handling, and no cancellation record.
5. **Unauthenticated statistics.** `GET /api/subscriptions/statistics` has no `RequireAuthorization`, so subscription counts are public.
6. **Client-supplied bureau placement (SUB-017).** `SubscribeRequest.BranchId` / `MatchmakerId` come from the browser and are stored without checking that the branch exists, belongs to the member's tenant or that the matchmaker works there.
7. **No concurrency protection (SUB-006, SUB-017).** No `RowVersion` and no unique filtered index on (owner, kind, Active); two parallel subscribe calls can leave two active subscriptions of the same kind.
8. **Plan code used as authorization.** `HasPaidPlanAsync` compares against the literal `FREE`; Interest and Shortlist limits are tied to "paid or not" rather than plan entitlements, against the spec's "do not use plan name as authorization".

## Gaps

### P0: commercial correctness and safety

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|--------------------|
| Payment-gated activation | Missing | Subscribe must create `PENDING_PAYMENT`, open a payment order through the Payment brick (which uses `IPaymentGateway`), and activate only on a verified `PaymentSucceeded` (webhook, never browser redirect). Zero-price plans need an explicit approved zero-cost activation path. | SUB-05, SUB-04; SUB-003, SUB-013 |
| Money in minor units | Missing | `PriceMinorUnits` (long) + ISO `Currency` + `TaxInclusive` on the plan version; migrate `PriceInRupees` × 100 with a backfill; display label derived, not stored. | SUB-01; SUB-016 |
| Immutable plan versions and snapshots | Missing | Product → Plan (version) with Draft/Active/Retired, `Version`, `EffectiveFromUtc/ToUtc`, `PublishedAtUtc`; published versions read-only; subscription stores `PlanVersionId`, `PriceSnapshot`, `TaxSnapshot`. | SUB-01, SUB-02; SUB-001, SUB-002, SUB-019 |
| Subscription aggregate and lifecycle | Missing | `SubscriptionNumber`, `SubscriberType`/`SubscriberId` (MEMBER, TENANT, BRANCH), the nine statuses and a rule class for allowed transitions, `SubscriptionHistory` (old/new status, actor, source, reason), `RowVersion`, status actually moved to `EXPIRED` by a job. | SUB-04, SUB-06; SUB-010, SUB-017 |
| Subscriber scope and authorization | Missing | No `SUBSCRIPTION.*` permissions in the Identity catalogue; endpoints use `SignedIn`/`Staff` or nothing. Need permission policies, ownership/tenant/branch checks, staff acting for members inside `IStaffScopeReader` scope, validated bureau placement, and auth on `/statistics`. | SUB-13, SUB-14; SUB-017 |
| Outbox events | Missing | No outbox. Publish `SubscriptionCreated`, `SubscriptionActivated`, `SubscriptionRenewed`, `SubscriptionPastDue`, `SubscriptionCancelled`, `SubscriptionExpired`, `EntitlementChanged`, `UsageLimitReached` in the same save; consume `PaymentSucceeded` / `PaymentFailed` / `PaymentRefunded` idempotently. | SUB-05, SUB-15; SUB-018 |
| Entitlement engine | Partial | `IFeatureGate` returns a bool from a string list. Spec needs `PlanEntitlement` (BOOLEAN, QUOTA, LIMIT, ENUM, CAPABILITY, `ValueJson`, `ResetPeriod`, `OveragePolicy`) and a decision contract returning `IsAllowed`, `Limit`, `Used`, `Remaining`, `ResetAtUtc`, `ReasonCode`, `EntitlementVersion`; deterministic, fail closed; replace `HasPaidPlanAsync` with entitlement reads for interest and shortlist limits. | SUB-03; SUB-004, SUB-005 |
| Unit tests | Missing | Create `tests/Matrimony.Subscription.Tests` for lifecycle transitions, entitlement decisions, proration and snapshot rules. | SUB-17 |

### P1: lifecycle completeness

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|--------------------|
| Quota counters | Missing | `EntitlementUsage` with atomic reserve / commit / release, idempotent commit keys, `RowVersion`; endpoints `POST /usage/reserve|commit|release`, `GET /{id}/usage`. | SUB-11; SUB-006, SUB-007, SUB-008 |
| Cancellation | Missing | `POST /{id}/cancel` with immediate or period-end effect, `CancelAtPeriodEnd`, actor, reason, effective date. | SUB-10; SUB-012 |
| Upgrade / downgrade / proration | Missing | `SubscriptionChange` records, server-side proration in minor units with explicit rounding, upgrade applied only after verified payment, downgrade with grace / read-only / remediation instead of silent loss. | SUB-09; SUB-013, SUB-014 |
| Renewal | Missing | `AutoRenew` with recorded consent, idempotent renewal worker on `IBackgroundJobScheduler`, no duplicate charge on retry, `SubscriptionInvoiceReference`. | SUB-08; SUB-009 |
| Trial, past due and grace | Missing | `TRIALING`, `PAST_DUE`, `GRACE_PERIOD`, `SUSPENDED` with versioned dunning/grace policy. | SUB-07; SUB-010, SUB-011 |
| Pause / resume | Missing | `POST /{id}/pause|resume` where the plan allows it. | SUB-06 |
| Admin catalogue | Missing | `POST /admin/products`, `/admin/plans`, `PUT /admin/plans/{id}/draft`, `POST /admin/plans/{id}/publish`, `GET /admin/subscriptions`; Metadata Portal Plans screen becomes an editor with draft/publish (US-14-02). | SUB-14; SUB-001 |
| Member subscription UI | Partial | Plans screen subscribes in one click. Missing: checkout through Payment, "my subscription" detail with history, usage, cancel, renew, upgrade/downgrade; Data Entry Portal selling bureau packages for walk-ins. | SUB-13 |
| Remaining read APIs | Missing | `GET /products`, `GET /plans/{id}`, `GET /plans/{id}/entitlements`, `GET /{id}`, `GET /{id}/history`, `POST /entitlements/evaluate`, `GET /entitlements/{subscriberType}/{subscriberId}`. | SUB-01, SUB-03 |

### P2: commercial extras and operations

| Area | Status | Gap | Story / acceptance |
|------|--------|-----|--------------------|
| Coupons and promotions | Missing | Coupon entity, eligibility, usage limits enforced concurrency-safely, redemption records, `POST /admin/promotions`. | SUB-12; SUB-015 |
| Notifications | Missing | Expiry reminder (US-14-03), renewal, past due, cancellation via `INotificationDispatcher` / Notification brick. | SUB-15 |
| Reconciliation and audit | Missing | `GET /admin/reconciliation` against Payment facts; `SUBSCRIPTION.AUDIT.VIEW` audit trail. | SUB-16; SUB-019 |
| Entitlement caching | Missing | Bounded-TTL cache through `ICacheStore` with invalidation on `EntitlementChanged` (NFR-14-01). | SUB-03 |
| Tenant and branch pricing | Missing | Plans are platform-wide; no tenant/branch price overrides (BR-14-03) and entities are not `ITenantScoped`. Waits for tenant resolution (JP7-06). | SUB-01 |
| Tenant and branch subscribers | Missing | Bureau plans, branch add-ons, `BRANCH_COUNT`, `STAFF_SEATS`, `REPORTING_LEVEL` features. | SUB-01, SUB-03 |
| Concurrency and integration tests | Missing | Parallel subscribe, quota reservation and coupon redemption tests; API-level authorization tests. | SUB-17 |
| Documentation | Partial | `README.md` endpoint and tool tables are stale; `REQUIREMENTS.md` still describes the older Draft v2 model. | — |

## Dependencies on other bricks

- **Payment (15):** order creation, verified `PaymentSucceeded` / `PaymentFailed` / `PaymentRefunded` facts, invoices. The brick is a skeleton today, so SUB-05 is blocked on it; Subscription must not call `IPaymentGateway` itself.
- **Identity (01):** `SUBSCRIPTION.*` permission codes in the catalogue and role assignments.
- **Tenant (10) / Branch (11) / Matchmaker (12):** validating bureau placement and tenant/branch subscribers (`IBranchDirectory`, `ITenantDirectory` exist in SharedKernel).
- **Notification (18):** reminders and lifecycle messages.
- **Feature consumers (Search, Interest, Shortlist, Chat, Profile, Matchmaker):** must move from `HasPaidPlanAsync` / boolean gates to the entitlement decision contract and reserve/commit usage.

## Suggested implementation order

1. Money and catalogue: Product + immutable Plan versions with `PriceMinorUnits`, `Currency`, entitlements; backfill the seven seeded plans (SUB-01, SUB-02).
2. Subscription aggregate, lifecycle rules, history, `RowVersion`, outbox, unit tests (SUB-04, SUB-06, SUB-17).
3. Authorization: `SUBSCRIPTION.*` permissions, scope checks, fix `/statistics` (SUB-017).
4. Payment integration through a SharedKernel contract implemented by Payment: `PENDING_PAYMENT` → `ACTIVE` only on verified success (SUB-05); switch the Plans screen to checkout.
5. Entitlement decision contract, usage reserve/commit/release, migrate Search/Interest/Shortlist (SUB-03, SUB-11).
6. Cancel, upgrade/downgrade with proration, renewal worker, trial/grace (SUB-07 to SUB-10).
7. Admin catalogue editor and member subscription screens (SUB-13, SUB-14).
8. Coupons, notifications, reconciliation, caching, concurrency tests (SUB-12, SUB-15, SUB-16).
