import type { PaymentOrderReview } from '@matrimony/api-client';
import type { PaymentDesk } from './PaymentDesk';

export interface PaymentDeskActionsProps {
  desk: PaymentDesk;
  review: PaymentOrderReview;
}
