import { useMemberBureau } from '../../hooks/useMemberBureau';
import { branchColumns, mapBranchRows, mapTenantRows, tenantColumns } from '../../mappers/memberRowsMapper';
import { can } from '../../mappers/memberWorkspaceMapper';
import type { MemberPanelProps } from '../../types/MemberPanelProps';
import { ActionRow } from '../actions/ActionRow';
import { SelectField } from '../inputs/SelectField';
import { DataTable } from '../display/DataTable';
import { FormCard } from '../layout/FormCard';
import { FormSection } from '../layout/FormSection';
import { TextField } from '../inputs/TextField';
import { ChangeError } from './ChangeError';
import { TenantTransferForm } from './TenantTransferForm';

export function MemberBureauPanel({ details }: MemberPanelProps) {
  const bureau = useMemberBureau(details.member.id);
  const sameTenant = bureau.names.branches.filter((branch) => branch.tenantId === details.primaryTenant?.tenantId && branch.id !== details.currentBranchId);
  return (
    <>
      <ChangeError error={bureau.change.error} />
      <DataTable title="Bureau associations" columns={tenantColumns} rows={mapTenantRows(bureau.tenants.data ?? [], bureau.names)} emptyMessage="This member does not belong to a bureau." />
      <DataTable title="Branch history" columns={branchColumns} rows={mapBranchRows(bureau.history.data ?? [], bureau.names)} emptyMessage="No branch assigned yet." hasStatusColumn={false} />
      {can(details, 'TransferBranch') && details.primaryTenant && (
        <FormCard title="Transfer to another branch" subtitle={`Current branch: ${bureau.names.branchName(details.currentBranchId)} · Bureau: ${bureau.names.tenantName(details.primaryTenant.tenantId)}. A branch of another bureau needs a bureau transfer.`}>
          <FormSection title="Destination">
            <SelectField label="Destination branch" options={sameTenant.map((branch) => branch.name)} selected={sameTenant.filter((branch) => branch.id === bureau.form.values.target).map((branch) => branch.name)} onChange={(selected) => bureau.form.bind('target')(sameTenant.find((branch) => branch.name === selected[0])?.id ?? '')} isRequired />
            <TextField label="Transfer reason" value={bureau.form.values.remarks} onChangeText={bureau.form.bind('remarks')} isRequired />
          </FormSection>
          <ActionRow actions={[{ label: bureau.change.isBusy ? 'Transferring…' : 'Confirm transfer', onPress: bureau.transfer }]} />
        </FormCard>
      )}
      {can(details, 'TransferTenant') && <TenantTransferForm details={details} />}
    </>
  );
}
