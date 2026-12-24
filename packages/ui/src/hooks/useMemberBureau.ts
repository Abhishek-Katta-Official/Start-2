import { memberManagementApi } from '@matrimony/api-client';
import { useBureauNames } from './useBureauNames';
import { useMemberRecords } from './useMemberRecords';

export function useMemberBureau(memberId: string) {
  const tenants = useMemberRecords(memberId, 'tenants', memberManagementApi.listTenants);
  const history = useMemberRecords(memberId, 'branches', memberManagementApi.listBranchHistory);
  return { tenants, history, names: useBureauNames() };
}
