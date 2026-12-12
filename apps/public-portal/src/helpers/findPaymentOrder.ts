import type { PaymentOrder } from '@matrimony/api-client';

export const findPaymentOrder = (orders: readonly PaymentOrder[] | undefined, orderNumber: string | undefined) =>
  (orderNumber ? orders?.find((order) => order.orderNumber === orderNumber) : orders?.[0]) ?? null;
