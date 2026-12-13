import { useChangePassword } from '../../hooks/useChangePassword';
import { useSignOutAction } from '../../hooks/useSignOutAction';
import type { AccountCenterProps } from '../../types/AccountCenterProps';
import { ActionRow } from '../actions/ActionRow';
import { FormCard } from '../layout/FormCard';
import { Notice } from '../feedback/Notice';
import { TextField } from '../inputs/TextField';

export function SecurityTab({ onSignedOut }: AccountCenterProps) {
  const view = useChangePassword();
  const signOut = useSignOutAction(onSignedOut);
  return (
    <>
      <FormCard title="Password" subtitle="Changing your password signs out your other devices. Leave the current password empty if you have never set one.">
        {view.action.error && <Notice tone="danger" title={view.action.error} />}
        {view.message && <Notice tone="success" title={view.message} />}
        <TextField label="Current password" value={view.form.values.current} onChangeText={view.form.bind('current')} isSecure />
        <TextField label="New password" value={view.form.values.next} onChangeText={view.form.bind('next')} hint="At least 12 characters." isSecure isRequired />
        <TextField label="Confirm new password" value={view.form.values.confirm} onChangeText={view.form.bind('confirm')} isSecure isRequired />
        <ActionRow actions={[{ label: view.action.isBusy ? 'Saving…' : 'Save password', onPress: view.save }]} />
      </FormCard>
      <FormCard title="Sign out" subtitle="Sign out of this device, or of every device where you are signed in.">
        <ActionRow actions={[{ label: 'Sign out', onPress: () => void signOut(false) }, { label: 'Sign out everywhere', onPress: () => void signOut(true), variant: 'secondary' }]} />
      </FormCard>
    </>
  );
}
