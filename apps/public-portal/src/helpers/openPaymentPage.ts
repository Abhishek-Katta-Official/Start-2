import { router, type Href } from 'expo-router';
import type { SubscriptionCheckout } from '@matrimony/api-client';
import { leaveForPaymentPage } from './leaveForPaymentPage';
import { paymentStatusRoute } from './paymentStatusRoute';

export function openPaymentPage({ payment }: SubscriptionCheckout) {
  return !payment
    ? router.replace('/plans' as Href)
    : payment.checkoutUrl
      ? leaveForPaymentPage(payment.checkoutUrl, paymentStatusRoute(payment.orderNumber))
      : router.replace(paymentStatusRoute(payment.orderNumber));
}
