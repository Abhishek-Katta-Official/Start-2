export interface PaymentTransaction {
  id: string;
  transactionType: string;
  status: string;
  gatewayReference: string | null;
  amountMinorUnits: number;
  currency: string;
  failureCode: string | null;
  occurredOn: string;
}
