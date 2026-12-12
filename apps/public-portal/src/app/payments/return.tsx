import { useLocalSearchParams } from 'expo-router';
import { ScreenContainer } from '@matrimony/ui';
import { RequireSession } from '../../components/RequireSession';
import { PaymentStatusPanel } from '../../components/payments/PaymentStatusPanel';

export default function PaymentStatusScreen() {
  const { order } = useLocalSearchParams<{ order?: string }>();
  return (
    <ScreenContainer overline={order ?? 'Your latest payment'} title="Payment status" subtitle="We trust only the bank's confirmation, never the browser, so this page waits until the payment partner tells us.">
      <RequireSession>
        <PaymentStatusPanel orderNumber={order} />
      </RequireSession>
    </ScreenContainer>
  );
}
