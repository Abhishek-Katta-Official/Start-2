import type { PlanSubscription } from './PlanSubscription';

export interface MySubscriptions {
  effectivePlanCode: string;
  membershipPlan: PlanSubscription | null;
  bureauService: PlanSubscription | null;
  featureCodes: string[];
  pendingPayments: PlanSubscription[];
}
