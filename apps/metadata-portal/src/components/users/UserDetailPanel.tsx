import { ActionRow, Notice, SettingsPanel, describeError } from '@matrimony/ui';
import { configurationFooterActions } from '../../helpers/configurationFooterActions';
import type { UserDetailPanelProps } from '../../types/UserDetailPanelProps';
import { buildUserRows } from './buildUserRows';

export function UserDetailPanel({ view }: UserDetailPanelProps) {
  const user = view.selected;
  return !user ? (
    <SettingsPanel title="Selected user" subtitle="Choose a user in the list to manage their role, sign-in and preference profile." rows={[]} />
  ) : (
    <>
      {view.administration.error && <Notice tone="danger" title={describeError(view.administration.error) ?? ''} />}
      <SettingsPanel
        title={`Selected: ${view.directory.names.get(user.id) ?? user.phoneNumber}`}
        subtitle={`${user.phoneNumber} · last sign-in ${user.lastSignInOn ? new Date(user.lastSignInOn).toLocaleString() : 'never'}`}
        rows={buildUserRows(view, user)}
        footer={<ActionRow actions={configurationFooterActions(view.allocations).slice(1, 2).map((action) => ({ ...action, label: 'Publish allocations' }))} />}
      />
    </>
  );
}
