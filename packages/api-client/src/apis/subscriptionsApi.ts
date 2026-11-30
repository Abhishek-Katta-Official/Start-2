import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { MySubscriptions } from '../types/MySubscriptions';
import type { SubscriptionPlan } from '../types/SubscriptionPlan';

export const subscriptionsApi = {
  listPlans: () => requestJson<SubscriptionPlan[]>(apiUrl('subscriptions/plans')),
  readMine: () => requestJson<MySubscriptions>(apiUrl('subscriptions/me')),
  subscribe: (planCode: string, branchId?: string, matchmakerId?: string) =>
    requestJson<MySubscriptions>(apiUrl('subscriptions/me'), {
      method: 'POST',
      body: JSON.stringify({ planCode, branchId: branchId ?? null, matchmakerId: matchmakerId ?? null }),
    }),
};
