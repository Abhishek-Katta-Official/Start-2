import { useMutation, useQueryClient } from '@tanstack/react-query';
import { matchmakerDeskApi as desk, matchmakerKeys } from '@matrimony/api-client';
import type { DeskCall } from '../types/DeskCall';
import type { DeskChanges } from '../types/DeskChanges';

export function useDeskChanges(memberUserId: string): DeskChanges {
  const client = useQueryClient();
  const change = useMutation({ mutationFn: (call: DeskCall) => call(), onSettled: () => client.invalidateQueries({ queryKey: matchmakerKeys.desk() }) });
  return {
    error: change.error,
    isBusy: change.isPending,
    recordPermission: (recording) => change.mutate(() => desk.recordPermission(memberUserId, recording)),
    withdrawPermission: () => change.mutate(() => desk.withdrawPermission(memberUserId)),
    propose: (proposal, onDone) => change.mutate(() => desk.propose(memberUserId, proposal), { onSuccess: onDone }),
    withdrawProposal: (proposalId) => change.mutate(() => desk.withdrawProposal(memberUserId, proposalId)),
    assign: (reassignment) => change.mutate(() => desk.assign(memberUserId, reassignment)),
  };
}
