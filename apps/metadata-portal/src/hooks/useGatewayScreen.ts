import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { paymentAdministrationApi, paymentKeys } from '@matrimony/api-client';
import { webhookTabs } from '../constants/paymentTabs';

export function useGatewayScreen() {
  const gateway = useQuery({ queryKey: paymentKeys.gateway(), queryFn: paymentAdministrationApi.describeGateway });
  const receipts = useQuery({ queryKey: paymentKeys.webhookReceipts(), queryFn: paymentAdministrationApi.listWebhookReceipts, refetchInterval: 15_000 });
  const orders = useQuery({ queryKey: paymentKeys.adminOrders(), queryFn: () => paymentAdministrationApi.listOrders() });
  const [tab, setTab] = useState<string>(webhookTabs[0]);
  return { gateway, receipts, orders, tab, setTab };
}
