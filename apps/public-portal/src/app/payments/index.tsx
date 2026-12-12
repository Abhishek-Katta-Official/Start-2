import { ScreenContainer } from '@matrimony/ui';
import { RequireSession } from '../../components/RequireSession';
import { PaymentHistoryPanel } from '../../components/payments/PaymentHistoryPanel';

export default function PaymentHistoryScreen() {
  return (
    <ScreenContainer overline="Payments and invoices" title="Payment history" subtitle="Every payment on your account. Open one to see what happened.">
      <RequireSession>
        <PaymentHistoryPanel />
      </RequireSession>
    </ScreenContainer>
  );
}
