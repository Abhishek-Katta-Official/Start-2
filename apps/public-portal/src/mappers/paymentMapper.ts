import type { DataTableRow, TimelineItem } from '@matrimony/ui';
import { humanize, shortDate } from '@matrimony/ui';
import type { PaymentOrder, PaymentOrderDetail, PaymentOrderStatus, SubscriptionPlan } from '@matrimony/api-client';
import { formatMinorUnits } from '../helpers/formatMinorUnits';
import type { PaymentOutcome } from '../types/PaymentOutcome';
import type { PaymentSummaryItem } from '../types/PaymentSummaryItem';

const formatMoment = (value: string) => new Date(value).toLocaleString(undefined, { day: 'numeric', month: 'short', hour: '2-digit', minute: '2-digit' });

const statusLabels: Record<PaymentOrderStatus, string> = {
  Created: 'Waiting', Pending: 'Pending', Captured: 'Paid', Failed: 'Failed', Cancelled: 'Cancelled', Expired: 'Expired', PartiallyRefunded: 'Partly refunded', Refunded: 'Refunded',
};

const outcomes: Record<PaymentOrderStatus, Omit<PaymentOutcome, 'message'>> = {
  Created: { tone: 'info', title: 'Waiting for the payment' },
  Pending: { tone: 'info', title: 'Confirming with the bank' },
  Captured: { tone: 'success', title: 'Payment received' },
  Failed: { tone: 'danger', title: 'Payment failed' },
  Cancelled: { tone: 'warning', title: 'Payment cancelled' },
  Expired: { tone: 'warning', title: 'Payment page expired' },
  PartiallyRefunded: { tone: 'info', title: 'Partly refunded' },
  Refunded: { tone: 'info', title: 'Refunded' },
};

const outcomeMessages: Record<PaymentOrderStatus, string> = {
  Created: 'Finish paying on the secure payment page. This page updates by itself once the bank confirms.',
  Pending: 'The bank is confirming your payment. This usually takes a few seconds.',
  Captured: 'We confirmed the payment with the payment partner. Your plan is active now.',
  Failed: 'No money was taken. You can choose the plan again and try another method.',
  Cancelled: 'No money was taken.',
  Expired: 'The payment page was open for more than 30 minutes. No money was taken; choose the plan again to retry.',
  PartiallyRefunded: 'Part of this payment was refunded to your original payment method.',
  Refunded: 'This payment was refunded to your original payment method.',
};

export const describePaymentStatus = (status: PaymentOrderStatus) => statusLabels[status];

export const mapPaymentOutcome = (order: PaymentOrder): PaymentOutcome => ({ ...outcomes[order.status], message: outcomeMessages[order.status] });

export const mapPaymentRows = (orders: readonly PaymentOrder[], onOpen: (order: PaymentOrder) => void): DataTableRow[] =>
  orders.map((order) => ({
    key: order.id,
    onPress: () => onOpen(order),
    cells: [`${order.orderNumber} · ${shortDate(order.createdOn)}`, humanize(order.purpose.toLowerCase()), formatMinorUnits(order.amountMinorUnits, order.currency), describePaymentStatus(order.status)],
  }));

export const mapPaymentSummary = (order: PaymentOrder): PaymentSummaryItem[] => [
  { title: 'Amount', value: formatMinorUnits(order.amountMinorUnits, order.currency), description: order.capturedOn ? `Paid ${formatMoment(order.capturedOn)}` : `Started ${formatMoment(order.createdOn)}` },
  { title: 'Order', value: order.orderNumber, description: order.gateway ? `Through ${order.gateway === 'PaymentPlugin' ? 'our payment partner' : order.gateway}` : 'Not sent to a gateway yet' },
  { title: 'Status', value: describePaymentStatus(order.status), description: order.capturedOn ? 'Confirmed by a signed message from the gateway' : `Page expires ${formatMoment(order.expiresOn)}` },
];

export const mapPaymentTimeline = (detail: PaymentOrderDetail): TimelineItem[] => [
  { key: 'created', title: 'Order created', detail: formatMinorUnits(detail.order.amountMinorUnits, detail.order.currency), meta: formatMoment(detail.order.createdOn) },
  ...detail.transactions.map((transaction) => ({
    key: transaction.id,
    title: `${humanize(transaction.transactionType.toLowerCase())} ${transaction.status.toLowerCase()}`,
    detail: transaction.failureCode ? humanize(transaction.failureCode) : formatMinorUnits(transaction.amountMinorUnits, transaction.currency),
    meta: formatMoment(transaction.occurredOn),
  })),
];

export const describePayAction = (plan: SubscriptionPlan) => (plan.priceMinorUnits ? `Pay ${plan.priceLabel} securely` : `Start ${plan.name}`);

export const mapCheckoutSummary = (plan: SubscriptionPlan): PaymentSummaryItem[] => [
  { title: plan.name, value: plan.priceLabel, description: plan.tagline },
  { title: 'Included', value: `${plan.features.length} features`, description: plan.features.join(' · ') },
  { title: 'Secure payment', value: 'UPI, card, net banking', description: 'You pay on our payment partner\'s page. We never see your card or UPI PIN.' },
];
