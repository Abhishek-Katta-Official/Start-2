import type { MemberDetails } from '@matrimony/api-client';
import { memberManagementApi } from '@matrimony/api-client';
import { emptyReason } from '../mappers/memberFormMapper';
import { mapTenantTransfer } from '../mappers/tenantTransferMapper';
import { useBureauNames } from './useBureauNames';
import { useFormState } from './useFormState';
import { useMemberChange } from './useMemberChange';

export function useTenantTransfer(details: MemberDetails) {
  const names = useBureauNames();
  const form = useFormState(emptyReason);
  const change = useMemberChange();
  const request = mapTenantTransfer(form.values, names);
  const submit = () => change.run(() => (details.primaryTenant
    ? memberManagementApi.transferTenant(details.member.id, details.primaryTenant.id, { destinationTenantId: request.tenantId, destinationBranchId: request.branchId, reason: form.values.remarks })
    : memberManagementApi.associateTenant(details.member.id, { tenantId: request.tenantId, isPrimary: true, externalMemberReference: null, branchId: request.branchId })));
  return { names, form, change, submit, tenantBranches: names.branches.filter((branch) => branch.tenantId === request.tenantId) };
}
