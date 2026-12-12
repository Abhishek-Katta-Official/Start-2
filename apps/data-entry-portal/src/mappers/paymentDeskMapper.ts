import { colors } from '@matrimony/config';
import type { OfflinePayment, OfflinePaymentRecording, PaymentOrder, PaymentOrderReview, PaymentRefund, RefundRequestBody } from '@matrimony/api-client';
import type { DataTableRow, InfoCardProps, TimelineItem } from '@matrimony/ui';
import { describePaymentStatus, formatMinorUnits, humanize, shortDate } from '@matrimony/ui';
import { offlinePaymentMethods } from '../constants/offlinePaymentMethods';
import { formatWhen } from '../helpers/formatWhen';
import type { PaymentDeskSelection } from '../types/PaymentDeskSelection';
import type { OfflinePaymentFormValues } from '../types/forms/OfflinePaymentFormValues';
import type { RefundFormValues } from '../types/forms/RefundFormValues';

const tabStatuses: Record<string, readonly string[]> = {
  'Awaiting payment': ['Created', 'Pending'],
  Paid: ['Captured', 'PartiallyRefunded', 'Refunded'],
};

const todayText = () => new Date().toLocaleDateString('en-CA');

const money = (amountMinorUnits: number, currency: string) => formatMinorUnits(amountMinorUnits, currency);

export const orderNumbersOf = (orders: readonly PaymentOrder[] | undefined): ReadonlyMap<string, string> => new Map((orders ?? []).map((order) => [order.id, order.orderNumber]));

export const emptyOfflinePaymentForm = (): OfflinePaymentFormValues => ({ method: ['Cash'], reference: '', receivedOn: todayText(), note: '' });

export const mapOfflineRecording = (values: OfflinePaymentFormValues, order: PaymentOrder): OfflinePaymentRecording => ({
  method: offlinePaymentMethods[values.method[0] ?? 'Cash'] ?? 'Cash',
  reference: values.reference.trim(),
  amountMinorUnits: order.amountMinorUnits,
  receivedOn: new Date(`${values.receivedOn || todayText()}T00:00:00`).toISOString(),
  note: values.note.trim() || null,
});

export const mapRefundForm = (order: PaymentOrder): RefundFormValues => ({ amount: String(order.refundableMinorUnits / 100), reason: '' });

export const mapRefundRequest = (values: RefundFormValues): RefundRequestBody => ({ amountMinorUnits: Math.round(Number(values.amount || 0) * 100), reason: values.reason.trim() });

export const mapOrderRows = (orders: readonly PaymentOrder[] | undefined, tab: string, select: (selection: PaymentDeskSelection) => void): DataTableRow[] =>
  (orders ?? [])
    .filter((order) => tabStatuses[tab]?.includes(order.status))
    .map((order) => ({
      key: order.id,
      onPress: () => select({ tab, orderId: order.id, settlementId: null }),
      cells: [order.orderNumber, `${humanize(order.purpose.toLowerCase())} · ${shortDate(order.createdOn)}`, order.gateway ?? '—', money(order.amountMinorUnits, order.currency), describePaymentStatus(order.status)],
    }));

export const mapOfflineRows = (payments: readonly OfflinePayment[] | undefined, orderNumbers: ReadonlyMap<string, string>, tab: string, select: (selection: PaymentDeskSelection) => void): DataTableRow[] =>
  (payments ?? []).map((payment) => ({
    key: payment.id,
    onPress: () => select({ tab, orderId: payment.paymentOrderId, settlementId: payment.id }),
    cells: [orderNumbers.get(payment.paymentOrderId) ?? '—', `${humanize(payment.method)} · ${payment.reference}`, formatWhen(payment.receivedOn), money(payment.amountMinorUnits, payment.currency), payment.status],
  }));

export const mapRefundRows = (refunds: readonly PaymentRefund[] | undefined, tab: string, select: (selection: PaymentDeskSelection) => void): DataTableRow[] =>
  (refunds ?? []).map((refund) => ({
    key: refund.id,
    onPress: () => select({ tab, orderId: refund.paymentOrderId, settlementId: refund.id }),
    cells: [refund.refundNumber, refund.reason, formatWhen(refund.requestedOn), money(refund.amountMinorUnits, refund.currency), refund.status],
  }));

export const mapDeskCards = (orders: readonly PaymentOrder[] | undefined, offline: readonly OfflinePayment[] | undefined, refunds: readonly PaymentRefund[] | undefined): InfoCardProps[] => [
  { title: 'Awaiting payment', value: String((orders ?? []).filter((order) => tabStatuses['Awaiting payment']?.includes(order.status)).length), description: 'Open orders in your branch', accentColor: colors.warning },
  { title: 'Offline to confirm', value: String((offline ?? []).length), description: 'Recorded by a colleague', accentColor: colors.accentSapphire },
  { title: 'Refunds to approve', value: String((refunds ?? []).length), description: 'Need a second person', accentColor: colors.danger },
];

export const mapDeskReviewCards = (review: PaymentOrderReview): InfoCardProps[] => [
  { title: review.order.orderNumber, value: money(review.order.amountMinorUnits, review.order.currency), description: describePaymentStatus(review.order.status), accentColor: colors.gold },
  { title: 'Refundable', value: money(review.order.refundableMinorUnits, review.order.currency), description: `${money(review.order.refundedMinorUnits, review.order.currency)} refunded so far`, accentColor: colors.accentSapphire },
];

export const mapDeskTimeline = (review: PaymentOrderReview): TimelineItem[] =>
  [
    { key: 'created', title: 'Order created', detail: humanize(review.order.purpose.toLowerCase()), meta: review.order.createdOn },
    ...review.offlinePayments.map((payment) => ({ key: payment.id, title: `Offline ${humanize(payment.method).toLowerCase()} ${payment.status.toLowerCase()}`, detail: payment.decisionNote ?? payment.reference, meta: payment.recordedOn })),
    ...review.transactions.map((transaction) => ({ key: transaction.id, title: `${humanize(transaction.transactionType.toLowerCase())} ${transaction.status.toLowerCase()}`, detail: transaction.gatewayReference ?? transaction.failureCode ?? undefined, meta: transaction.occurredOn })),
    ...review.refunds.map((refund) => ({ key: refund.id, title: `Refund ${refund.refundNumber} ${refund.status.toLowerCase()}`, detail: `${money(refund.amountMinorUnits, refund.currency)} · ${refund.reason}`, meta: refund.requestedOn })),
  ]
    .sort((first, second) => first.meta.localeCompare(second.meta))
    .map((item) => ({ ...item, meta: formatWhen(item.meta) }));
