import { describeError } from '../../formatting/describeError';
import { useAccountSessions } from '../../hooks/useAccountSessions';
import { DataTable } from '../display/DataTable';
import { Notice } from '../feedback/Notice';

export function SessionsTab() {
  const view = useAccountSessions();
  return (
    <>
      {view.revoke.error && <Notice tone="danger" title={describeError(view.revoke.error) ?? ''} />}
      <Notice tone="info" title="Tap an active device to sign it out." />
      <DataTable
        title="Signed-in devices"
        columns={['Device', 'Started', 'Last active', 'Status']}
        rows={(view.sessions.data ?? []).map((session) => ({
          key: session.id,
          cells: [`${session.deviceName ?? session.deviceType}${session.isCurrent ? ' (this device)' : ''}`, new Date(session.startedOn).toLocaleString(), new Date(session.lastActivityOn).toLocaleString(), session.status],
          onPress: session.status === 'Active' && !session.isCurrent ? () => view.revoke.mutate(session.id) : undefined,
        }))}
      />
    </>
  );
}
