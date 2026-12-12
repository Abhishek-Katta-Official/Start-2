import type { OfflinePayment } from './OfflinePayment';
import type { PaymentOrder } from './PaymentOrder';
import type { PaymentRefund } from './PaymentRefund';
import type { PaymentTransaction } from './PaymentTransaction';
import type { PaymentWebhookReceipt } from './PaymentWebhookReceipt';

export interface PaymentOrderReview {
  order: PaymentOrder;
  transactions: PaymentTransaction[];
  receipts: PaymentWebhookReceipt[];
  refunds: PaymentRefund[];
  offlinePayments: OfflinePayment[];
}
