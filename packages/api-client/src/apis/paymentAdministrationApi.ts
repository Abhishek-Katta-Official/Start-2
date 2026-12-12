import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { OfflinePayment } from '../types/OfflinePayment';
import type { OfflinePaymentRecording } from '../types/OfflinePaymentRecording';
import type { PaymentGateway } from '../types/PaymentGateway';
import type { PaymentOrder } from '../types/PaymentOrder';
import type { PaymentOrderReview } from '../types/PaymentOrderReview';
import type { PaymentRefund } from '../types/PaymentRefund';
import type { PaymentStatistics } from '../types/PaymentStatistics';
import type { PaymentWebhookReceipt } from '../types/PaymentWebhookReceipt';

const post = (body: object = {}) => ({ method: 'POST', body: JSON.stringify(body) });

const withStatus = (path: string, status?: string) => apiUrl(status ? `${path}?status=${encodeURIComponent(status)}` : path);

export const paymentAdministrationApi = {
  listOrders: (status?: string) => requestJson<PaymentOrder[]>(withStatus('payments/admin/orders', status)),
  review: (paymentOrderId: string) => requestJson<PaymentOrderReview>(apiUrl(`payments/admin/orders/${paymentOrderId}`)),
  listWebhookReceipts: () => requestJson<PaymentWebhookReceipt[]>(apiUrl('payments/admin/webhooks')),
  describeGateway: () => requestJson<PaymentGateway>(apiUrl('payments/admin/gateway')),
  calculateStatistics: () => requestJson<PaymentStatistics>(apiUrl('payments/statistics')),
  listRefunds: (status?: string) => requestJson<PaymentRefund[]>(withStatus('payments/admin/refunds', status)),
  approveRefund: (refundId: string, note: string | null) => requestJson<PaymentRefund>(apiUrl(`payments/admin/refunds/${refundId}/approve`), post({ note })),
  rejectRefund: (refundId: string, note: string | null) => requestJson<PaymentRefund>(apiUrl(`payments/admin/refunds/${refundId}/reject`), post({ note })),
  listOfflinePayments: (status?: string) => requestJson<OfflinePayment[]>(withStatus('payments/admin/offline', status)),
  recordOfflinePayment: (paymentOrderId: string, recording: OfflinePaymentRecording) => requestJson<OfflinePayment>(apiUrl(`payments/admin/offline/orders/${paymentOrderId}`), post(recording)),
  confirmOfflinePayment: (offlinePaymentId: string, note: string | null) => requestJson<OfflinePayment>(apiUrl(`payments/admin/offline/${offlinePaymentId}/confirm`), post({ note })),
  rejectOfflinePayment: (offlinePaymentId: string, note: string | null) => requestJson<OfflinePayment>(apiUrl(`payments/admin/offline/${offlinePaymentId}/reject`), post({ note })),
};
