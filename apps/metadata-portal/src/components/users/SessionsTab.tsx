import { identityAdminApi } from '@matrimony/api-client';
import { ActionRow, DataTable, Notice } from '@matrimony/ui';
import { formatMoment } from '../../helpers/describeUser';
import type { UserTabProps } from '../../types/UserTabProps';

export function SessionsTab({ user, view }: UserTabProps) {
  return (
    <>
      <Notice tone="info" title="Tap an active session to sign that device out." />
      <DataTable title="Sessions" columns={['Device', 'IP address', 'Last active', 'Status']} rows={user.sessions.map((session) => ({ key: session.id, cells: [session.deviceName ?? session.deviceType, session.ipAddress ?? '—', formatMoment(session.lastActivityOn), session.status], onPress: session.status === 'Active' ? () => view.change.mutate((id) => identityAdminApi.revokeSession(id, session.id)) : undefined }))} emptyMessage="No sessions." />
      <ActionRow actions={[{ label: 'Sign out everywhere', onPress: () => view.change.mutate(identityAdminApi.revokeAllSessions), variant: 'secondary' }]} />
    </>
  );
}
