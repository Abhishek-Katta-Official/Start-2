import { memberManagementApi } from '@matrimony/api-client';
import { emptyReason } from '../mappers/memberFormMapper';
import { useBureauNames } from './useBureauNames';
import { useFormState } from './useFormState';
import { useMemberChange } from './useMemberChange';
import { useMemberRecords } from './useMemberRecords';

export function useMemberBureau(memberId: string) {
  const tenants = useMemberRecords(memberId, 'tenants', memberManagementApi.listTenants);
  const history = useMemberRecords(memberId, 'branches', memberManagementApi.listBranchHistory);
  const names = useBureauNames();
  const form = useFormState(emptyReason);
  const change = useMemberChange();
  return { tenants, history, names, form, change, transfer: () => change.run(() => memberManagementApi.transferBranch(memberId, { branchId: form.values.target, reason: form.values.remarks })) };
}
