import type { DataTableRow, InfoCardProps, TimelineItem } from '@matrimony/ui';
import { describePaymentStatus, formatMinorUnits, humanize, shortDate } from '@matrimony/ui';
import { colors } from '@matrimony/config';
import type { PaymentGateway, PaymentOrder, PaymentOrderReview, PaymentStatistics, PaymentWebhookReceipt } from '@matrimony/api-client';

const formatMoment = (value: string) => new Date(value).toLocaleString(undefined, { day: 'numeric', month: 'short', hour: '2-digit', minute: '2-digit', second: '2-digit' });

const tabStatuses: Record<string, readonly string[]> = {
  Paid: ['Captured'],
  Open: ['Created', 'Pending'],
  Failed: ['Failed', 'Expired', 'Cancelled'],
  Refunded: ['Refunded', 'PartiallyRefunded'],
};

const webhookLabels: Record<PaymentWebhookReceipt['processingStatus'], string> = {
  Processed: 'Processed',
  Duplicate: 'Duplicate',
  Rejected: 'Rejected',
  Unmatched: 'Unmatched',
};

const describeWebhookResult = (receipt: PaymentWebhookReceipt) =>
  !receipt.isSignatureValid ? 'Bad signature' : receipt.failureCode ? humanize(receipt.failureCode) : receipt.processingStatus === 'Duplicate' ? 'Already processed' : 'Accepted';

export const filterPaymentOrders = (orders: readonly PaymentOrder[] | undefined, tab: string) =>
  (orders ?? []).filter((order) => tab === 'All' || tabStatuses[tab]?.includes(order.status));

export const filterWebhookReceipts = (receipts: readonly PaymentWebhookReceipt[] | undefined, tab: string) =>
  (receipts ?? []).filter((receipt) => tab === 'All' || receipt.processingStatus === tab);

export const mapPaymentStatisticsCards = (statistics: PaymentStatistics | undefined): InfoCardProps[] => [
  { title: 'Captured', value: statistics ? formatMinorUnits(statistics.capturedMinorUnits, 'INR') : '—', description: `${statistics?.capturedCount ?? 0} paid orders`, accentColor: colors.success },
  { title: 'Success rate', value: statistics?.totalCount ? `${Math.round((statistics.capturedCount / statistics.totalCount) * 100)}%` : '—', description: `${statistics?.totalCount ?? 0} orders in total`, accentColor: colors.accentEmerald },
  { title: 'Open', value: String(statistics?.openCount ?? 0), description: 'Waiting for the gateway', accentColor: colors.warning },
  { title: 'Failed or expired', value: String(statistics?.failedCount ?? 0), description: 'No money taken', accentColor: colors.danger },
];

export const mapPaymentOrderRows = (orders: readonly PaymentOrder[], select: (orderId: string) => void): DataTableRow[] =>
  orders.map((order) => ({
    key: order.id,
    onPress: () => select(order.id),
    cells: [order.orderNumber, `${humanize(order.purpose.toLowerCase())} · ${shortDate(order.createdOn)}`, order.gateway ?? '—', formatMinorUnits(order.amountMinorUnits, order.currency), describePaymentStatus(order.status)],
  }));

export const mapWebhookRows = (receipts: readonly PaymentWebhookReceipt[], orderNumbers: ReadonlyMap<string, string>): DataTableRow[] =>
  receipts.map((receipt) => ({
    key: receipt.id,
    cells: [formatMoment(receipt.receivedOn), receipt.gateway, receipt.paymentOrderId ? orderNumbers.get(receipt.paymentOrderId) ?? 'Unknown order' : '—', describeWebhookResult(receipt), webhookLabels[receipt.processingStatus]],
  }));

export const mapOrderNumbers = (orders: readonly PaymentOrder[] | undefined): ReadonlyMap<string, string> =>
  new Map((orders ?? []).map((order) => [order.id, order.orderNumber]));

export const mapReviewTimeline = (review: PaymentOrderReview): TimelineItem[] =>
  [
    { key: 'created', title: 'Order created', detail: `${formatMinorUnits(review.order.amountMinorUnits, review.order.currency)} · ${humanize(review.order.purpose.toLowerCase())}`, meta: review.order.createdOn },
    ...review.receipts.map((receipt) => ({ key: receipt.id, title: `Webhook from ${receipt.gateway}`, detail: `${describeWebhookResult(receipt)} · ${receipt.processingStatus}`, meta: receipt.receivedOn })),
    ...review.transactions.map((transaction) => ({ key: transaction.id, title: `${humanize(transaction.transactionType.toLowerCase())} ${transaction.status.toLowerCase()}`, detail: transaction.gatewayReference ?? transaction.failureCode ?? undefined, meta: transaction.occurredOn })),
  ]
    .sort((first, second) => first.meta.localeCompare(second.meta))
    .map((item) => ({ ...item, meta: formatMoment(item.meta) }));

export const mapReviewCards = (review: PaymentOrderReview): InfoCardProps[] => [
  { title: review.order.orderNumber, value: formatMinorUnits(review.order.amountMinorUnits, review.order.currency), description: describePaymentStatus(review.order.status), accentColor: colors.gold },
  { title: 'Gateway', value: review.order.gateway ?? 'Not sent', description: review.order.failureCode ? humanize(review.order.failureCode) : `Expires ${formatMoment(review.order.expiresOn)}`, accentColor: colors.accentSapphire },
];

export const mapGatewayCards = (gateway: PaymentGateway | undefined, receipts: readonly PaymentWebhookReceipt[] | undefined): InfoCardProps[] => [
  { title: 'Provider', value: gateway?.name ?? '—', description: gateway?.isSimulated ? 'Development adapter: captures at once, no money moves.' : 'Payment plug-in service: Razorpay primary, Cashfree failover.', accentColor: colors.gold },
  { title: 'Webhook URL', value: gateway?.webhookPath ?? '—', description: 'Register this on the plug-in dashboard. Pay-Signature is checked with a 5-minute replay window.', accentColor: colors.accentSapphire },
  { title: 'Rejected webhooks', value: String((receipts ?? []).filter((receipt) => receipt.processingStatus === 'Rejected').length), description: `Of the last ${(receipts ?? []).length} received`, accentColor: colors.danger },
];
