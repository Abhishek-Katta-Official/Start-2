import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { ChangeTimeline, FormCard, InfoCard, Notice, describeError } from '@matrimony/ui';
import { mapDeskReviewCards, mapDeskTimeline } from '../../mappers/paymentDeskMapper';
import type { PaymentDeskAsideProps } from '../../types/PaymentDeskAsideProps';
import { PaymentDeskActions } from './PaymentDeskActions';

export function PaymentDeskAside({ desk }: PaymentDeskAsideProps) {
  return !desk.selection ? (
    <FormCard title="Order details" subtitle="Select an order to record an offline payment, request a refund, or decide a colleague's request." />
  ) : desk.review.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : desk.review.error || !desk.review.data ? (
    <Notice tone="danger" title={describeError(desk.review.error) ?? 'The order could not be loaded.'} />
  ) : (
    <>
      {mapDeskReviewCards(desk.review.data).map((card) => <InfoCard key={card.title} {...card} />)}
      <PaymentDeskActions desk={desk} review={desk.review.data} />
      <ChangeTimeline title="What happened" items={mapDeskTimeline(desk.review.data)} emptyMessage="No activity yet." />
    </>
  );
}
