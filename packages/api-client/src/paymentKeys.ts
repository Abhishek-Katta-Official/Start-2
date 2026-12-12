export const paymentKeys = {
  all: ['payments'] as const,
  mine: () => [...paymentKeys.all, 'mine'] as const,
  order: (paymentOrderId: string) => [...paymentKeys.all, 'order', paymentOrderId] as const,
};
