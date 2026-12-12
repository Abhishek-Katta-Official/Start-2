import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { ChangeTimeline, FormCard, InfoCard, Notice, describeError } from '@matrimony/ui';
import { mapReviewCards, mapReviewTimeline } from '../../mappers/paymentConsoleMapper';
import type { PaymentReviewPanelProps } from '../../types/PaymentReviewPanelProps';

export function PaymentReviewPanel({ view }: PaymentReviewPanelProps) {
  return !view.selectedId ? (
    <FormCard title="Order details" subtitle="Select an order to see its transactions and every webhook the gateway sent for it." />
  ) : view.review.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : view.review.error || !view.review.data ? (
    <Notice tone="danger" title={describeError(view.review.error) ?? 'The order could not be loaded.'} />
  ) : (
    <>
      {mapReviewCards(view.review.data).map((card) => <InfoCard key={card.title} {...card} />)}
      <ChangeTimeline title="What happened" items={mapReviewTimeline(view.review.data)} emptyMessage="No gateway activity yet." />
    </>
  );
}
