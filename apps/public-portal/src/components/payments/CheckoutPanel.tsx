import { ActivityIndicator } from 'react-native';
import { router, type Href } from 'expo-router';
import { colors } from '@matrimony/config';
import { ActionRow, Notice, describeError } from '@matrimony/ui';
import { useCheckout } from '../../hooks/useCheckout';
import { describePayAction, mapCheckoutSummary } from '../../mappers/paymentMapper';
import type { CheckoutPanelProps } from '../../types/CheckoutPanelProps';
import { PaymentSummaryGrid } from './PaymentSummaryGrid';

export function CheckoutPanel({ planCode }: CheckoutPanelProps) {
  const checkout = useCheckout(planCode);
  return checkout.plans.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : !checkout.plan ? (
    <Notice tone="warning" title="This plan cannot be bought online" message="Choose another plan, or ask your bureau about plans priced on request." />
  ) : (
    <>
      <PaymentSummaryGrid items={mapCheckoutSummary(checkout.plan)} />
      {checkout.pay.error && <Notice tone="danger" title={describeError(checkout.pay.error) ?? 'The payment could not start.'} />}
      {checkout.pay.isPending ? (
        <ActivityIndicator color={colors.primary} />
      ) : (
        <ActionRow actions={[{ label: describePayAction(checkout.plan), onPress: () => checkout.pay.mutate(), variant: 'gold' }, { label: 'Back to plans', onPress: () => router.replace('/plans' as Href), variant: 'secondary' }]} />
      )}
    </>
  );
}
