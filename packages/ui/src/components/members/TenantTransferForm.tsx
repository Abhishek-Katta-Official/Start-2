import { useTenantTransfer } from '../../hooks/useTenantTransfer';
import type { MemberPanelProps } from '../../types/MemberPanelProps';
import { ActionRow } from '../actions/ActionRow';
import { SelectField } from '../inputs/SelectField';
import { FormCard } from '../layout/FormCard';
import { FormSection } from '../layout/FormSection';
import { TextField } from '../inputs/TextField';
import { ChangeError } from './ChangeError';

export function TenantTransferForm({ details }: MemberPanelProps) {
  const transfer = useTenantTransfer(details);
  const form = transfer.form;
  return (
    <FormCard title={details.primaryTenant ? 'Transfer to another bureau' : 'Associate with a bureau'} subtitle={details.primaryTenant ? `Current bureau: ${transfer.names.tenantName(details.primaryTenant.tenantId)}. The old association is kept as Transferred.` : 'The member is not served by a bureau yet.'}>
      <ChangeError error={transfer.change.error} />
      <FormSection title="Destination">
        <SelectField label="Bureau" options={transfer.names.tenants.filter((tenant) => tenant.id !== details.primaryTenant?.tenantId).map((tenant) => tenant.name)} selected={form.values.kind ? [form.values.kind] : []} onChange={(selected) => form.bind('kind')(selected[0] ?? '')} isRequired />
        <SelectField label="Branch" options={transfer.tenantBranches.map((branch) => branch.name)} selected={form.values.target ? [form.values.target] : []} onChange={(selected) => form.bind('target')(selected[0] ?? '')} />
        {details.primaryTenant && <TextField label="Transfer reason" value={form.values.remarks} onChangeText={form.bind('remarks')} isRequired />}
      </FormSection>
      <ActionRow actions={[{ label: transfer.change.isBusy ? 'Saving…' : details.primaryTenant ? 'Confirm bureau transfer' : 'Associate', onPress: transfer.submit }]} />
    </FormCard>
  );
}
