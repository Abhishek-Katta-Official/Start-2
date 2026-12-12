import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { ActionRow, ChangeTimeline, Notice, describeError } from '@matrimony/ui';
import { listPaymentActions } from '../../helpers/listPaymentActions';
import { usePaymentStatus } from '../../hooks/usePaymentStatus';
import { mapPaymentOutcome, mapPaymentSummary, mapPaymentTimeline } from '../../mappers/paymentMapper';
import type { PaymentStatusPanelProps } from '../../types/PaymentStatusPanelProps';
import { PaymentSummaryGrid } from './PaymentSummaryGrid';

export function PaymentStatusPanel({ orderNumber }: PaymentStatusPanelProps) {
  const status = usePaymentStatus(orderNumber);
  return status.orders.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : status.orders.error ? (
    <Notice tone="danger" title={describeError(status.orders.error) ?? 'Payments could not be loaded.'} />
  ) : !status.order ? (
    <Notice tone="warning" title="We could not find this payment" message="Open your payment history to see every payment on your account." />
  ) : (
    <>
      <Notice {...mapPaymentOutcome(status.order)} />
      <PaymentSummaryGrid items={mapPaymentSummary(status.order)} />
      {status.detail.data && <ChangeTimeline title="What happened" items={mapPaymentTimeline(status.detail.data)} />}
      <ActionRow actions={listPaymentActions(status.order)} />
    </>
  );
}
