import { useMutation, useQueryClient } from '@tanstack/react-query';
import { branchKeys, type BranchDeskDetail } from '@matrimony/api-client';
import type { BranchSectionProps } from '../types/BranchSectionProps';

export function useBranchChange({ detail, onSaved }: BranchSectionProps) {
  const client = useQueryClient();
  return useMutation({
    mutationFn: (change: () => Promise<BranchDeskDetail>) => change(),
    onSuccess: (saved) => [client.setQueryData(branchKeys.deskBranch(detail.branch.id), saved), onSaved?.(saved)],
    onSettled: () => client.invalidateQueries({ queryKey: branchKeys.all }),
  });
}
