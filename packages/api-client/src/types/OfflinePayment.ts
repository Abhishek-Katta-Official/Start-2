import type { OfflinePaymentMethod } from './OfflinePaymentMethod';
import type { OfflinePaymentStatus } from './OfflinePaymentStatus';

export interface OfflinePayment {
  id: string;
  paymentOrderId: string;
  method: OfflinePaymentMethod;
  reference: string;
  amountMinorUnits: number;
  currency: string;
  receivedOn: string;
  note: string | null;
  status: OfflinePaymentStatus;
  recordedByUserId: string;
  recordedOn: string;
  decidedByUserId: string | null;
  decidedOn: string | null;
  decisionNote: string | null;
}
