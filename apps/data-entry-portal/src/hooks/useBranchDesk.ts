import { useQuery } from '@tanstack/react-query';
import { branchDeskApi, branchKeys, branchMovesApi } from '@matrimony/api-client';
import { useMyPermissionCodes } from './useMyPermissionCodes';

export function useBranchDesk() {
  const codes = useMyPermissionCodes();
  const branches = useQuery({ queryKey: branchKeys.desk(), queryFn: branchDeskApi.list });
  const moves = useQuery({ queryKey: branchKeys.moves(true), queryFn: () => branchMovesApi.list(true) });
  return { codes, branches, waitingCount: (moves.data ?? []).filter((move) => move.availableActions.includes('accept')).length };
}
