import { useQuery } from '@tanstack/react-query';
import { paymentAdministrationApi, paymentKeys } from '@matrimony/api-client';

export function usePaymentDeskQueries(selectedOrderId: string | null) {
  const orders = useQuery({ queryKey: paymentKeys.adminOrders(), queryFn: () => paymentAdministrationApi.listOrders(), refetchInterval: 20_000 });
  const offline = useQuery({ queryKey: paymentKeys.offlinePayments('Recorded'), queryFn: () => paymentAdministrationApi.listOfflinePayments('Recorded') });
  const refunds = useQuery({ queryKey: paymentKeys.refunds('Requested'), queryFn: () => paymentAdministrationApi.listRefunds('Requested') });
  const review = useQuery({ queryKey: paymentKeys.review(selectedOrderId ?? ''), queryFn: () => paymentAdministrationApi.review(selectedOrderId ?? ''), enabled: !!selectedOrderId });
  return { orders, offline, refunds, review };
}
