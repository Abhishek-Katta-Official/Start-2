import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { PaymentOrder } from '../types/PaymentOrder';
import type { PaymentOrderDetail } from '../types/PaymentOrderDetail';

export const paymentsApi = {
  listMine: () => requestJson<PaymentOrder[]>(apiUrl('payments/orders/mine')),
  findMine: (paymentOrderId: string) => requestJson<PaymentOrderDetail>(apiUrl(`payments/orders/${paymentOrderId}`)),
};
