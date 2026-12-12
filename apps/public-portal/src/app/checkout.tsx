import { useLocalSearchParams } from 'expo-router';
import { ScreenContainer } from '@matrimony/ui';
import { RequireSession } from '../components/RequireSession';
import { CheckoutPanel } from '../components/payments/CheckoutPanel';

export default function CheckoutScreen() {
  const { plan } = useLocalSearchParams<{ plan?: string }>();
  return (
    <ScreenContainer overline="Secure payment" title="Checkout" subtitle="Check your plan, then finish paying on our payment partner's secure page. Your plan starts once the bank confirms.">
      <RequireSession>
        <CheckoutPanel planCode={plan} />
      </RequireSession>
    </ScreenContainer>
  );
}
