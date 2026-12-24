import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { branchKeys, branchMovesApi } from '@matrimony/api-client';

export function useMemberBranchMoves(memberUserId?: string) {
  const client = useQueryClient();
  const queryKey = branchKeys.memberMoves(memberUserId);
  const moves = useQuery({ queryKey, queryFn: () => branchMovesApi.listForMember(memberUserId) });
  const refuse = useMutation({ mutationFn: (moveId: string) => branchMovesApi.refuse(moveId, memberUserId), onSuccess: (updated) => client.setQueryData(queryKey, updated), onError: () => client.invalidateQueries({ queryKey }) });
  return { open: (moves.data ?? []).filter((move) => move.canRefuse), latest: moves.data?.[0] ?? null, refuse };
}
