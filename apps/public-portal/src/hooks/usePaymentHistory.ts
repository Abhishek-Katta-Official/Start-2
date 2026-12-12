import { useQuery } from '@tanstack/react-query';
import { router } from 'expo-router';
import { paymentKeys, paymentsApi, type PaymentOrder } from '@matrimony/api-client';
import { paymentStatusRoute } from '../helpers/paymentStatusRoute';
import { mapPaymentRows } from '../mappers/paymentMapper';

const openOrder = (order: PaymentOrder) => router.push(paymentStatusRoute(order.orderNumber));

export function usePaymentHistory() {
  const orders = useQuery({ queryKey: paymentKeys.mine(), queryFn: paymentsApi.listMine });
  return { orders, rows: mapPaymentRows(orders.data ?? [], openOrder) };
}
