import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { DataTable, InfoCard, Notice, ResponsiveGrid, ScreenContainer, SegmentedTabs, describeError } from '@matrimony/ui';
import { RequirePlatformAdmin } from '../components/RequirePlatformAdmin';
import { PaymentReviewPanel } from '../components/payments/PaymentReviewPanel';
import { paymentTabs } from '../constants/paymentTabs';
import { usePaymentsScreen } from '../hooks/usePaymentsScreen';
import { filterPaymentOrders, mapPaymentOrderRows, mapPaymentStatisticsCards } from '../mappers/paymentConsoleMapper';

function Payments() {
  const view = usePaymentsScreen();
  return (
    <ScreenContainer overline="Commerce · payment orders" title="Payments" subtitle="Orders, transactions and gateway webhooks. The browser is never trusted: only a signed webhook with a matching amount marks an order paid." aside={<PaymentReviewPanel view={view} />}>
      <ResponsiveGrid>
        {mapPaymentStatisticsCards(view.statistics.data).map((card) => <InfoCard key={card.title} {...card} />)}
      </ResponsiveGrid>
      <SegmentedTabs tabs={paymentTabs} active={view.tab} onChange={view.setTab} />
      {view.orders.error && <Notice tone="danger" title={describeError(view.orders.error) ?? 'Payments could not be loaded.'} />}
      {view.orders.isPending ? (
        <ActivityIndicator color={colors.primary} />
      ) : (
        <DataTable title="Orders" columns={['Order', 'Purpose', 'Gateway', 'Amount', 'Status']} rows={mapPaymentOrderRows(filterPaymentOrders(view.orders.data, view.tab), view.select)} emptyMessage="No orders in this view." hasStatusColumn />
      )}
    </ScreenContainer>
  );
}

export default function PaymentsScreen() {
  return (
    <RequirePlatformAdmin>
      <Payments />
    </RequirePlatformAdmin>
  );
}
