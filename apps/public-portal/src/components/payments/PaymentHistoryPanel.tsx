import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { DataTable, Notice, countLabel, describeError } from '@matrimony/ui';
import { usePaymentHistory } from '../../hooks/usePaymentHistory';

export function PaymentHistoryPanel() {
  const history = usePaymentHistory();
  return history.orders.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : history.orders.error ? (
    <Notice tone="danger" title={describeError(history.orders.error) ?? 'Payments could not be loaded.'} />
  ) : (
    <DataTable title={countLabel(history.rows.length, 'payment', 'payments')} columns={['Order', 'For', 'Amount', 'Status']} rows={history.rows} emptyMessage="No payments yet. Choose a plan to get started." hasStatusColumn />
  );
}
