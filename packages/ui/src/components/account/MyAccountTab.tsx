import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { describeError } from '../../formatting/describeError';
import { useAccountProfile } from '../../hooks/useAccountProfile';
import { ActionRow } from '../actions/ActionRow';
import { SettingsPanel } from './SettingsPanel';
import { StatusPill } from '../feedback/StatusPill';
import { TextField } from '../inputs/TextField';
import { Notice } from '../feedback/Notice';

export function MyAccountTab() {
  const view = useAccountProfile();
  const user = view.me.data;
  return !user ? (
    <ActivityIndicator color={colors.primary} />
  ) : (
    <>
      {view.save.error && <Notice tone="danger" title={describeError(view.save.error) ?? ''} />}
      {view.save.isSuccess && <Notice tone="success" title="Display name saved." />}
      <SettingsPanel
        title="My account"
        subtitle={`${user.email ?? user.phoneNumber ?? ''} · ${user.role}`}
        rows={[
          { label: 'Display name', isStacked: true, control: <TextField label="Display name" isLabelHidden value={view.displayName} onChangeText={view.setDisplayName} maxLength={150} /> },
          { label: 'Account status', control: <StatusPill label={user.accountStatus} /> },
          { label: 'Email verified', control: <StatusPill label={user.isEmailVerified ? 'Verified' : 'Pending'} /> },
          { label: 'Mobile verified', control: <StatusPill label={user.isPhoneVerified ? 'Verified' : 'Pending'} /> },
          { label: 'Password', description: user.hasPassword ? 'You can sign in with a password.' : 'You sign in with a mobile code. Set a password on the Security tab.', control: <StatusPill label={user.hasPassword ? 'On' : 'Off'} /> },
        ]}
        footer={<ActionRow actions={[{ label: view.save.isPending ? 'Saving…' : 'Save', onPress: () => view.save.mutate() }]} />}
      />
    </>
  );
}
