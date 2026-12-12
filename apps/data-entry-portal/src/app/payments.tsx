import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { InfoCard, Notice, ResponsiveGrid, ScreenContainer, SegmentedTabs, describeError } from '@matrimony/ui';
import { RequireStaff } from '../components/RequireStaff';
import { PaymentDeskAside } from '../components/payments/PaymentDeskAside';
import { PaymentDeskTable } from '../components/payments/PaymentDeskTable';
import { paymentDeskTabs } from '../constants/paymentDeskTabs';
import { usePaymentDesk } from '../hooks/usePaymentDesk';
import { mapDeskCards } from '../mappers/paymentDeskMapper';

function PaymentDeskScreen() {
  const desk = usePaymentDesk();
  return (
    <ScreenContainer overline="Branch desk · payments" title="Payments" subtitle="Record cash, UPI and cheque payments taken at the branch, and request refunds. A second person confirms each one." aside={<PaymentDeskAside desk={desk} />}>
      <ResponsiveGrid>
        {mapDeskCards(desk.orders.data, desk.offline.data, desk.refunds.data).map((card) => <InfoCard key={card.title} {...card} />)}
      </ResponsiveGrid>
      <SegmentedTabs tabs={paymentDeskTabs} active={desk.tab} onChange={desk.setTab} />
      {desk.orders.error && <Notice tone="danger" title={describeError(desk.orders.error) ?? 'Payments could not be loaded.'} />}
      {desk.orders.isPending ? <ActivityIndicator color={colors.primary} /> : <PaymentDeskTable desk={desk} />}
    </ScreenContainer>
  );
}

export default function PaymentsScreen() {
  return (
    <RequireStaff>
      <PaymentDeskScreen />
    </RequireStaff>
  );
}
