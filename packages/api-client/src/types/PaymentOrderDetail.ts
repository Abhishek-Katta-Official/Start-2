import type { PaymentOrder } from './PaymentOrder';
import type { PaymentTransaction } from './PaymentTransaction';

export interface PaymentOrderDetail {
  order: PaymentOrder;
  transactions: PaymentTransaction[];
}
