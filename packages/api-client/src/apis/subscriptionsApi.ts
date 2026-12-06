import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { CancelSubscriptionRequest } from '../types/CancelSubscriptionRequest';
import type { MySubscriptions } from '../types/MySubscriptions';
import type { PlanSubscription } from '../types/PlanSubscription';
import type { SubscriptionCheckout } from '../types/SubscriptionCheckout';
import type { SubscriptionPlan } from '../types/SubscriptionPlan';

export const subscriptionsApi = {
  listPlans: () => requestJson<SubscriptionPlan[]>(apiUrl('subscriptions/plans')),
  readMine: () => requestJson<MySubscriptions>(apiUrl('subscriptions/me')),
  listAllMine: () => requestJson<PlanSubscription[]>(apiUrl('subscriptions/me/all')),
  subscribe: (planCode: string, branchId?: string, matchmakerId?: string) =>
    requestJson<SubscriptionCheckout>(apiUrl('subscriptions/me'), {
      method: 'POST',
      body: JSON.stringify({ planCode, branchId: branchId ?? null, matchmakerId: matchmakerId ?? null }),
    }),
  cancel: (subscriptionId: string, request: CancelSubscriptionRequest) =>
    requestJson<PlanSubscription>(apiUrl(`subscriptions/me/${subscriptionId}/cancel`), { method: 'POST', body: JSON.stringify(request) }),
};
