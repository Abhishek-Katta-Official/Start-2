import type { PaymentOrder } from '@matrimony/api-client';
import { findPaymentOrder } from './findPaymentOrder';
import { isPaymentFinal } from './isPaymentFinal';

export function isAwaitingPayment(orders: readonly PaymentOrder[] | undefined, orderNumber: string | undefined) {
  const order = findPaymentOrder(orders, orderNumber);
  return !!order && !isPaymentFinal(order.status);
}
