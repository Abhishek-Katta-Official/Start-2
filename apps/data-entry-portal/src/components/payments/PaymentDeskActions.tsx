import type { PaymentOrderReview } from '@matrimony/api-client';
import { OfflinePaymentForm } from './OfflinePaymentForm';
import { RefundRequestForm } from './RefundRequestForm';
import { SettlementDecisionForm } from './SettlementDecisionForm';
import type { PaymentDeskActionsProps } from '../../types/PaymentDeskActionsProps';

const isOpen = (review: PaymentOrderReview) => review.order.status === 'Created' || (review.order.status === 'Pending' && review.offlinePayments.every((payment) => payment.status !== 'Recorded'));

export function PaymentDeskActions({ desk, review }: PaymentDeskActionsProps) {
  const settlementId = desk.selection?.settlementId;
  return settlementId ? (
    <SettlementDecisionForm key={settlementId} kind={desk.tab === 'Refunds to approve' ? 'refund' : 'offline'} settlementId={settlementId} onDone={desk.clear} />
  ) : isOpen(review) ? (
    <OfflinePaymentForm key={review.order.id} order={review.order} onDone={desk.clear} />
  ) : review.order.refundableMinorUnits > 0 ? (
    <RefundRequestForm key={review.order.id} order={review.order} onDone={desk.clear} />
  ) : null;
}
