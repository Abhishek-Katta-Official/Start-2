import type { OfflinePaymentMethod } from '@matrimony/api-client';

export const offlinePaymentMethods: Readonly<Record<string, OfflinePaymentMethod>> = {
  Cash: 'Cash',
  UPI: 'Upi',
  Cheque: 'Cheque',
  'Bank transfer': 'BankTransfer',
  Card: 'Card',
};
