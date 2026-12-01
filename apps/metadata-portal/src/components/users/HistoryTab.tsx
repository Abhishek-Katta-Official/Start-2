import { DataTable } from '@matrimony/ui';
import { formatMoment } from '../../helpers/describeUser';
import type { UserTabProps } from '../../types/UserTabProps';

export function HistoryTab({ user }: UserTabProps) {
  return (
    <DataTable
      title="Recent sign-in attempts"
      columns={['When', 'Method', 'IP address', 'Result']}
      rows={user.loginAttempts.map((attempt, index) => ({ key: `${attempt.attemptedOn}-${index}`, cells: [formatMoment(attempt.attemptedOn), attempt.method, attempt.ipAddress ?? '—', attempt.isSuccessful ? 'Approved' : attempt.failureReason ?? 'Failed'] }))}
      emptyMessage="No sign-in attempts recorded yet."
    />
  );
}
