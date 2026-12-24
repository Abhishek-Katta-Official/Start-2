import { useQuery } from '@tanstack/react-query';
import { branchDeskApi, branchKeys } from '@matrimony/api-client';

export function useBranchDetail(branchId: string) {
  return useQuery({ queryKey: branchKeys.deskBranch(branchId), queryFn: () => branchDeskApi.read(branchId) });
}
