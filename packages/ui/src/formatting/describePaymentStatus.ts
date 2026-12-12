const statusLabels: Record<string, string> = {
  Created: 'Waiting',
  Pending: 'Pending',
  Captured: 'Paid',
  Failed: 'Failed',
  Cancelled: 'Cancelled',
  Expired: 'Expired',
  PartiallyRefunded: 'Partly refunded',
  Refunded: 'Refunded',
};

export const describePaymentStatus = (status: string) => statusLabels[status] ?? status;
