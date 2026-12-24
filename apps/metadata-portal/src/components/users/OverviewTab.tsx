import { useState } from 'react';
import { identityAdminApi } from '@matrimony/api-client';
import { ActionRow, SettingsPanel, StatusPill, TextField, type ActionItem } from '@matrimony/ui';
import { formatMoment } from '../../helpers/describeUser';
import type { UserTabProps } from '../../types/UserTabProps';

const actionsFor = (status: string): ('suspend' | 'reactivate' | 'unlock' | 'deactivate')[] =>
  status === 'Locked' ? ['unlock', 'suspend'] : status === 'Suspended' || status === 'Deactivated' ? ['reactivate'] : ['suspend', 'deactivate'];

export function OverviewTab({ user, view }: UserTabProps) {
  const [reason, setReason] = useState('');
  const actions: ActionItem[] = actionsFor(user.summary.status).map((action, index) => ({
    label: action.charAt(0).toUpperCase() + action.slice(1),
    onPress: () => view.change.mutate((id) => identityAdminApi.applyAction(id, action, reason)),
    variant: index === 0 ? 'primary' : 'secondary',
  }));
  return (
    <SettingsPanel
      title="Account"
      subtitle={`Public ID ${user.summary.publicId}`}
      rows={[
        { label: 'Status', description: user.statusReason ?? undefined, control: <StatusPill label={user.summary.status} /> },
        { label: 'Email', description: user.summary.email ?? 'None', control: <StatusPill label={user.summary.isEmailVerified ? 'Verified' : 'Pending'} /> },
        { label: 'Mobile', description: user.summary.phoneNumber ?? 'None', control: <StatusPill label={user.summary.isPhoneVerified ? 'Verified' : 'Pending'} /> },
        { label: 'Password', control: <StatusPill label={user.hasPassword ? 'On' : 'Off'} /> },
        { label: 'Failed sign-ins', description: user.lockedUntil ? `Locked until ${formatMoment(user.lockedUntil)}` : undefined, control: <StatusPill label={String(user.failedLoginCount)} /> },
        { label: 'Reason for the change', description: 'Required to suspend or deactivate. Recorded in the change history.', isStacked: true, control: <TextField label="Reason" isLabelHidden value={reason} onChangeText={setReason} maxLength={300} /> },
      ]}
      footer={<ActionRow actions={actions} />}
    />
  );
}
