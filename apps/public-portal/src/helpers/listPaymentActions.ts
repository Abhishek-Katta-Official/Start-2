import { router, type Href } from 'expo-router';
import type { ActionItem } from '@matrimony/ui';
import type { PaymentOrder } from '@matrimony/api-client';

const go = (path: string) => () => router.push(path as Href);

export const listPaymentActions = (order: PaymentOrder): ActionItem[] =>
  order.status === 'Captured'
    ? [{ label: 'Start matching', onPress: go('/matches'), variant: 'gold' }, { label: 'Payment history', onPress: go('/payments'), variant: 'secondary' }]
    : order.status === 'Created' || order.status === 'Pending'
      ? [{ label: 'Payment history', onPress: go('/payments'), variant: 'secondary' }]
      : [{ label: 'Choose a plan again', onPress: go('/plans'), variant: 'gold' }, { label: 'Payment history', onPress: go('/payments'), variant: 'secondary' }];
