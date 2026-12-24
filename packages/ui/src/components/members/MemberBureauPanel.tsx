import { useMemberBureau } from '../../hooks/useMemberBureau';
import { branchColumns, mapBranchRows, mapTenantRows, tenantColumns } from '../../mappers/memberRowsMapper';
import { can } from '../../mappers/memberWorkspaceMapper';
import type { MemberPanelProps } from '../../types/MemberPanelProps';
import { BranchMoveNotice } from '../branches/BranchMoveNotice';
import { DataTable } from '../display/DataTable';
import { BranchMoveForm } from './BranchMoveForm';
import { TenantTransferForm } from './TenantTransferForm';

export function MemberBureauPanel({ details }: MemberPanelProps) {
  const bureau = useMemberBureau(details.member.id);
  const isStaff = can(details, 'AssignBranch');
  return (
    <>
      {!isStaff && <BranchMoveNotice memberUserId={details.member.userId} />}
      <DataTable title="Bureau associations" columns={tenantColumns} rows={mapTenantRows(bureau.tenants.data ?? [], bureau.names)} emptyMessage="This member does not belong to a bureau." />
      <DataTable title="Branch history" columns={branchColumns} rows={mapBranchRows(bureau.history.data ?? [], bureau.names)} emptyMessage="No branch assigned yet." hasStatusColumn={false} />
      {isStaff && details.primaryTenant && <BranchMoveForm details={details} names={bureau.names} />}
      {can(details, 'TransferTenant') && <TenantTransferForm details={details} />}
    </>
  );
}
