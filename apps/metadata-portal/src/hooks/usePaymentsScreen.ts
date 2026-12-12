import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { paymentAdministrationApi, paymentKeys } from '@matrimony/api-client';
import { paymentTabs } from '../constants/paymentTabs';

export function usePaymentsScreen() {
  const orders = useQuery({ queryKey: paymentKeys.adminOrders(), queryFn: () => paymentAdministrationApi.listOrders(), refetchInterval: 15_000 });
  const statistics = useQuery({ queryKey: paymentKeys.statistics(), queryFn: paymentAdministrationApi.calculateStatistics, refetchInterval: 15_000 });
  const [tab, setTab] = useState<string>(paymentTabs[0]);
  const [selectedId, select] = useState<string | null>(null);
  const review = useQuery({ queryKey: paymentKeys.review(selectedId ?? ''), queryFn: () => paymentAdministrationApi.review(selectedId ?? ''), enabled: !!selectedId });
  return { orders, statistics, tab, setTab, selectedId, select, review };
}
