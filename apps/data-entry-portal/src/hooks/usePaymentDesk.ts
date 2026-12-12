import { useState } from 'react';
import { paymentDeskTabs } from '../constants/paymentDeskTabs';
import type { PaymentDeskSelection } from '../types/PaymentDeskSelection';
import { usePaymentDeskQueries } from './usePaymentDeskQueries';

export function usePaymentDesk() {
  const [tab, setTab] = useState<string>(paymentDeskTabs[0]);
  const [chosen, select] = useState<PaymentDeskSelection | null>(null);
  const selection = chosen?.tab === tab ? chosen : null;
  const queries = usePaymentDeskQueries(selection?.orderId ?? null);
  return { tab, setTab, selection, select, clear: () => select(null), ...queries };
}
