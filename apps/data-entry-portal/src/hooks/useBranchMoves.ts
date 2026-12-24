import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { branchKeys, branchMovesApi } from '@matrimony/api-client';
import { branchMoveTabs } from '../constants/branchMoveTabs';

export function useBranchMoves() {
  const [tab, setTab] = useState<string>(branchMoveTabs[0]);
  const isOpenOnly = tab === branchMoveTabs[0];
  const moves = useQuery({ queryKey: branchKeys.moves(isOpenOnly), queryFn: () => branchMovesApi.list(isOpenOnly) });
  return { tab, setTab, isOpenOnly, moves };
}
