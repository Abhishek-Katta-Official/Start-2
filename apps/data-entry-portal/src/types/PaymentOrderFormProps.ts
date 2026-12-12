import type { PaymentOrder } from '@matrimony/api-client';

export interface PaymentOrderFormProps {
  order: PaymentOrder;
  onDone: () => void;
}
