import type { PaymentOrderStatus } from '@matrimony/api-client';

const openStatuses: readonly PaymentOrderStatus[] = ['Created', 'Pending'];

export const isPaymentFinal = (status: PaymentOrderStatus) => !openStatuses.includes(status);
