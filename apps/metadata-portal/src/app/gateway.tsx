import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { DataTable, InfoCard, Notice, ResponsiveGrid, ScreenContainer, SegmentedTabs, describeError } from '@matrimony/ui';
import { RequirePlatformAdmin } from '../components/RequirePlatformAdmin';
import { webhookTabs } from '../constants/paymentTabs';
import { useGatewayScreen } from '../hooks/useGatewayScreen';
import { filterWebhookReceipts, mapGatewayCards, mapOrderNumbers, mapWebhookRows } from '../mappers/paymentConsoleMapper';

function Gateway() {
  const view = useGatewayScreen();
  return (
    <ScreenContainer overline="Commerce · Integrations:Payment" title="Payment gateway" subtitle="Which gateway the Payment brick uses and every webhook it received. Keys live in secret storage and are never shown here.">
      <ResponsiveGrid>
        {mapGatewayCards(view.gateway.data, view.receipts.data).map((card) => <InfoCard key={card.title} {...card} />)}
      </ResponsiveGrid>
      {view.gateway.data?.isSimulated && <Notice tone="warning" title="Payments are simulated" message="Set Integrations:Payment to PaymentPlugin and store the plug-in keys in secret storage to take real payments." />}
      <SegmentedTabs tabs={webhookTabs} active={view.tab} onChange={view.setTab} />
      {view.receipts.error && <Notice tone="danger" title={describeError(view.receipts.error) ?? 'Webhooks could not be loaded.'} />}
      {view.receipts.isPending ? (
        <ActivityIndicator color={colors.primary} />
      ) : (
        <DataTable title="Webhook receipts" columns={['Received', 'Gateway', 'Order', 'Result', 'Status']} rows={mapWebhookRows(filterWebhookReceipts(view.receipts.data, view.tab), mapOrderNumbers(view.orders.data))} emptyMessage="No webhooks received yet." hasStatusColumn />
      )}
    </ScreenContainer>
  );
}

export default function GatewayScreen() {
  return (
    <RequirePlatformAdmin>
      <Gateway />
    </RequirePlatformAdmin>
  );
}
