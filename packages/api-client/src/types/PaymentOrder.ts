import type { PaymentOrderStatus } from './PaymentOrderStatus';

export interface PaymentOrder {
  id: string;
  orderNumber: string;
  purpose: string;
  businessReferenceId: string;
  amountMinorUnits: number;
  currency: string;
  status: PaymentOrderStatus;
  gateway: string | null;
  createdOn: string;
  expiresOn: string;
  capturedOn: string | null;
  failureCode: string | null;
  payerUserId: string;
  refundedMinorUnits: number;
  refundableMinorUnits: number;
  tenantId: string | null;
  branchId: string | null;
}
