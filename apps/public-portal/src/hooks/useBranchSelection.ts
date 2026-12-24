import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { branchKeys, bureauApi } from '@matrimony/api-client';
import type { BranchSelection } from '../types/BranchSelection';

export function useBranchSelection(): BranchSelection {
  const branches = useQuery({ queryKey: branchKeys.finder(), queryFn: bureauApi.listBranches });
  const [selectedNames, select] = useState<string[]>([]);
  return { branches, selectedNames, select, branch: branches.data?.find((item) => item.name === selectedNames[0]) };
}
