import type { OfflinePaymentMethod } from './OfflinePaymentMethod';

export interface OfflinePaymentRecording {
  method: OfflinePaymentMethod;
  reference: string;
  amountMinorUnits: number;
  receivedOn: string;
  note: string | null;
}
