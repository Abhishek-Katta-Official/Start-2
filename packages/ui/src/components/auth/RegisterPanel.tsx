import { useRegistration } from '../../hooks/useRegistration';
import type { RegisterPanelProps } from '../../types/RegisterPanelProps';
import { ActionRow } from '../actions/ActionRow';
import { SelectField } from '../inputs/SelectField';
import { DevelopmentCodeNotice } from '../feedback/DevelopmentCodeNotice';
import { FormCard } from '../layout/FormCard';
import { Notice } from '../feedback/Notice';
import { TextField } from '../inputs/TextField';

export function RegisterPanel({ onRegistered, onSignIn }: RegisterPanelProps) {
  const view = useRegistration(onRegistered);
  const { form } = view;
  return view.challenge ? (
    <FormCard title="Verify your contact" subtitle={`We sent a 6-digit code to ${view.challenge.destination}.`}>
      {view.action.error && <Notice tone="danger" title={view.action.error} />}
      <DevelopmentCodeNotice code={view.challenge.developmentCode} />
      <TextField label="Verification code" value={view.code} onChangeText={view.setCode} keyboardType="number-pad" maxLength={6} isRequired />
      <ActionRow actions={[{ label: view.action.isBusy ? 'Verifying…' : 'Verify', onPress: view.verify }, { label: 'Resend code', onPress: view.resend, variant: 'ghost' }]} />
    </FormCard>
  ) : (
    <FormCard title="Create your account" subtitle="Use your email or mobile number. We'll send a code to verify it.">
      {view.action.error && <Notice tone="danger" title={view.action.error} />}
      <TextField label="Display name" value={form.values.displayName} onChangeText={form.bind('displayName')} maxLength={150} />
      <TextField label="Email or mobile number" value={form.values.identifier} onChangeText={form.bind('identifier')} keyboardType="email-address" isRequired />
      <TextField label="Password" value={form.values.password} onChangeText={form.bind('password')} hint="At least 12 characters. Don't include your email or phone." isSecure isRequired />
      <TextField label="Confirm password" value={form.values.confirmPassword} onChangeText={form.bind('confirmPassword')} isSecure isRequired />
      <SelectField label="I accept the terms and privacy policy" options={['Yes']} selected={form.values.acceptTerms ? [form.values.acceptTerms] : []} onChange={(selected) => form.bind('acceptTerms')(selected[0] ?? '')} isRequired />
      <ActionRow actions={[{ label: view.action.isBusy ? 'Registering…' : 'Register', onPress: view.register }, { label: 'I already have an account', onPress: onSignIn, variant: 'ghost' }]} />
    </FormCard>
  );
}
