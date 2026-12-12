export interface PaymentWebhookReceipt {
  id: string;
  gateway: string;
  reference: string;
  isSignatureValid: boolean;
  processingStatus: 'Processed' | 'Duplicate' | 'Rejected' | 'Unmatched';
  failureCode: string | null;
  paymentOrderId: string | null;
  receivedOn: string;
}
