import { useMutation, useQueryClient } from '@tanstack/react-query';
import { branchKeys, type BranchDeskDetail } from '@matrimony/api-client';

export function useBranchChange(branchId: string) {
  const client = useQueryClient();
  return useMutation({
    mutationFn: (change: () => Promise<BranchDeskDetail>) => change(),
    onSuccess: (detail) => client.setQueryData(branchKeys.deskBranch(branchId), detail),
    onSettled: () => client.invalidateQueries({ queryKey: branchKeys.all }),
  });
}
