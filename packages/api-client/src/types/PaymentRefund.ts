import type { PaymentRefundStatus } from './PaymentRefundStatus';

export interface PaymentRefund {
  id: string;
  paymentOrderId: string;
  refundNumber: string;
  amountMinorUnits: number;
  currency: string;
  reason: string;
  status: PaymentRefundStatus;
  requestedByUserId: string;
  requestedOn: string;
  decidedByUserId: string | null;
  decidedOn: string | null;
  decisionNote: string | null;
  gatewayRefundReference: string | null;
  failureCode: string | null;
  completedOn: string | null;
}
