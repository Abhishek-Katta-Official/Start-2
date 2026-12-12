export const paymentKeys = {
  all: ['payments'] as const,
  mine: () => [...paymentKeys.all, 'mine'] as const,
  order: (paymentOrderId: string) => [...paymentKeys.all, 'order', paymentOrderId] as const,
  adminOrders: (status?: string) => [...paymentKeys.all, 'admin', 'orders', status ?? 'all'] as const,
  refunds: (status?: string) => [...paymentKeys.all, 'admin', 'refunds', status ?? 'all'] as const,
  offlinePayments: (status?: string) => [...paymentKeys.all, 'admin', 'offline', status ?? 'all'] as const,
  review: (paymentOrderId: string) => [...paymentKeys.all, 'admin', 'review', paymentOrderId] as const,
  webhookReceipts: () => [...paymentKeys.all, 'admin', 'webhooks'] as const,
  gateway: () => [...paymentKeys.all, 'admin', 'gateway'] as const,
  statistics: () => [...paymentKeys.all, 'statistics'] as const,
};
