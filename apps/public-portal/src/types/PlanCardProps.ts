import type { SubscriptionPlan } from '@matrimony/api-client';

export interface PlanCardProps {
  plan: SubscriptionPlan;
  isCurrent: boolean;
  canSubscribe: boolean;
  onSubscribe: () => void;
}
