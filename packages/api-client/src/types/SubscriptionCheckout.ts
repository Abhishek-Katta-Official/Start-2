import type { PaymentCheckout } from './PaymentCheckout';
import type { PlanSubscription } from './PlanSubscription';

export interface SubscriptionCheckout {
  subscription: PlanSubscription;
  payment: PaymentCheckout | null;
}
