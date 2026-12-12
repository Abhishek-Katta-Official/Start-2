import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { PaymentOrder } from '../types/PaymentOrder';
import type { PaymentOrderDetail } from '../types/PaymentOrderDetail';
import type { PaymentRefund } from '../types/PaymentRefund';
import type { RefundRequestBody } from '../types/RefundRequestBody';

export const paymentsApi = {
  listMine: () => requestJson<PaymentOrder[]>(apiUrl('payments/orders/mine')),
  findMine: (paymentOrderId: string) => requestJson<PaymentOrderDetail>(apiUrl(`payments/orders/${paymentOrderId}`)),
  requestRefund: (paymentOrderId: string, request: RefundRequestBody) =>
    requestJson<PaymentRefund>(apiUrl(`payments/orders/${paymentOrderId}/refunds`), { method: 'POST', body: JSON.stringify(request) }),
};
