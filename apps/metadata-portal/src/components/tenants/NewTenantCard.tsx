import { ActionRow, ChoiceChips, FormCard, TextField } from '@matrimony/ui';
import { tenantTypes } from '../../constants/tenantOptions';
import { useNewTenantForm } from '../../hooks/useNewTenantForm';
import type { TenantPanelProps } from '../../types/TenantPanelProps';

export function NewTenantCard({ view }: TenantPanelProps) {
  const { form, submit } = useNewTenantForm(view);
  return (
    <FormCard title="Create a bureau" subtitle="Platform only. Provisioning invites the owner and opens a default branch; activate when the readiness checks pass.">
      <TextField label="Tenant code (3-16 letters, digits, hyphens; cannot change later)" value={form.values.code} onChangeText={form.bind('code')} maxLength={16} />
      <ChoiceChips label="Type" options={tenantTypes} selected={[form.values.tenantType]} onChange={(selected) => form.bind('tenantType')(selected[0] ?? 'Bureau')} />
      <TextField label="Legal name" value={form.values.legalName} onChangeText={form.bind('legalName')} maxLength={200} />
      <TextField label="Display name" value={form.values.displayName} onChangeText={form.bind('displayName')} maxLength={150} />
      <TextField label="City" value={form.values.city} onChangeText={form.bind('city')} maxLength={100} />
      <TextField label="Country (ISO, e.g. IN)" value={form.values.countryCode} onChangeText={form.bind('countryCode')} maxLength={2} />
      <TextField label="Currency (ISO, e.g. INR)" value={form.values.defaultCurrency} onChangeText={form.bind('defaultCurrency')} maxLength={3} />
      <TextField label="Time zone (IANA)" value={form.values.defaultTimeZone} onChangeText={form.bind('defaultTimeZone')} maxLength={64} />
      <TextField label="Culture" value={form.values.defaultCulture} onChangeText={form.bind('defaultCulture')} maxLength={16} />
      <TextField label="Primary contact name" value={form.values.primaryContactName} onChangeText={form.bind('primaryContactName')} maxLength={150} />
      <TextField label="Primary contact e-mail" value={form.values.primaryContactEmail} onChangeText={form.bind('primaryContactEmail')} keyboardType="email-address" />
      <TextField label="Primary contact phone" value={form.values.primaryContactPhone} onChangeText={form.bind('primaryContactPhone')} keyboardType="phone-pad" maxLength={20} />
      <TextField label="Owner e-mail (receives the invitation)" value={form.values.ownerEmail} onChangeText={form.bind('ownerEmail')} keyboardType="email-address" />
      <TextField label="Default branch name (optional)" value={form.values.defaultBranchName} onChangeText={form.bind('defaultBranchName')} maxLength={150} />
      <ActionRow actions={[{ label: 'Create and provision', onPress: submit }]} />
    </FormCard>
  );
}
