import { usePasswordSignIn } from '../../hooks/usePasswordSignIn';
import type { SignInPanelProps } from '../../types/SignInPanelProps';
import { ActionRow } from '../actions/ActionRow';
import { FormCard } from '../layout/FormCard';
import { Notice } from '../feedback/Notice';
import { TextField } from '../inputs/TextField';

export function PasswordSignInPanel({ audience, onSignedIn, onForgotPassword, onRegister }: SignInPanelProps) {
  const view = usePasswordSignIn(audience, onSignedIn);
  return (
    <FormCard title={audience === 'staff' ? 'Staff sign in' : 'Sign in'} subtitle="Use your email or mobile number and password.">
      {view.action.error && <Notice tone="danger" title={view.action.error} />}
      <TextField label="Email or mobile number" value={view.form.values.identifier} onChangeText={view.form.bind('identifier')} keyboardType="email-address" isRequired />
      <TextField label="Password" value={view.form.values.password} onChangeText={view.form.bind('password')} isRequired isSecure />
      <ActionRow actions={[
        { label: view.action.isBusy ? 'Signing in…' : 'Sign in', onPress: view.signIn },
        ...(onForgotPassword ? [{ label: 'Forgot password?', onPress: onForgotPassword, variant: 'ghost' as const }] : []),
        ...(onRegister ? [{ label: 'Create an account', onPress: onRegister, variant: 'ghost' as const }] : []),
      ]} />
    </FormCard>
  );
}
