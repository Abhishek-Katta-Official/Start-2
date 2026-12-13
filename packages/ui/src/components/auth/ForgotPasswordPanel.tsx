import { usePasswordRecovery } from '../../hooks/usePasswordRecovery';
import type { ForgotPasswordPanelProps } from '../../types/ForgotPasswordPanelProps';
import { ActionRow } from '../actions/ActionRow';
import { DevelopmentCodeNotice } from '../feedback/DevelopmentCodeNotice';
import { FormCard } from '../layout/FormCard';
import { Notice } from '../feedback/Notice';
import { TextField } from '../inputs/TextField';

export function ForgotPasswordPanel({ onSignIn }: ForgotPasswordPanelProps) {
  const view = usePasswordRecovery();
  const { form } = view;
  return view.done ? (
    <FormCard title="Password reset">
      <Notice tone="success" title={view.done} />
      <ActionRow actions={[{ label: 'Sign in', onPress: onSignIn }]} />
    </FormCard>
  ) : view.request ? (
    <FormCard title="Choose a new password" subtitle={view.request.message}>
      {view.action.error && <Notice tone="danger" title={view.action.error} />}
      <DevelopmentCodeNotice code={view.request.challenge?.developmentCode} />
      <TextField label="Code" value={form.values.code} onChangeText={form.bind('code')} keyboardType="number-pad" maxLength={6} isRequired />
      <TextField label="New password" value={form.values.newPassword} onChangeText={form.bind('newPassword')} hint="At least 12 characters." isSecure isRequired />
      <TextField label="Confirm new password" value={form.values.confirmPassword} onChangeText={form.bind('confirmPassword')} isSecure isRequired />
      <ActionRow actions={[{ label: view.action.isBusy ? 'Saving…' : 'Reset password', onPress: view.reset }, { label: 'Back to sign in', onPress: onSignIn, variant: 'ghost' }]} />
    </FormCard>
  ) : (
    <FormCard title="Forgot your password?" subtitle="Enter the email or mobile number you sign in with. If it belongs to an account, we'll send a code.">
      {view.action.error && <Notice tone="danger" title={view.action.error} />}
      <TextField label="Email or mobile number" value={form.values.identifier} onChangeText={form.bind('identifier')} keyboardType="email-address" isRequired />
      <ActionRow actions={[{ label: view.action.isBusy ? 'Sending…' : 'Send code', onPress: view.requestCode }, { label: 'Back to sign in', onPress: onSignIn, variant: 'ghost' }]} />
    </FormCard>
  );
}
