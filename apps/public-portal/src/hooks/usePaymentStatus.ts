import { useQuery } from '@tanstack/react-query';
import { paymentKeys, paymentsApi } from '@matrimony/api-client';
import { findPaymentOrder } from '../helpers/findPaymentOrder';
import { isAwaitingPayment } from '../helpers/isAwaitingPayment';

const pollingInterval = 3000;

export function usePaymentStatus(orderNumber: string | undefined) {
  const orders = useQuery({ queryKey: paymentKeys.mine(), queryFn: paymentsApi.listMine, refetchInterval: (query) => (isAwaitingPayment(query.state.data, orderNumber) ? pollingInterval : false) });
  const order = findPaymentOrder(orders.data, orderNumber);
  const detail = useQuery({ queryKey: [...paymentKeys.order(order?.id ?? ''), order?.status], queryFn: () => paymentsApi.findMine(order?.id ?? ''), enabled: !!order });
  return { orders, order, detail };
}
