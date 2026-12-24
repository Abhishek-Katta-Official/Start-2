import { useState } from 'react';
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { branchKeys, branchMovesApi } from '@matrimony/api-client';
import { toNoteOrNull } from '../helpers/toNoteOrNull';

export function useBranchMoveAnswer(moveId: string) {
  const client = useQueryClient();
  const [note, setNote] = useState('');
  const answer = useMutation({ mutationFn: (call: () => Promise<unknown>) => call(), onSettled: () => client.invalidateQueries({ queryKey: branchKeys.all }) });
  return {
    note,
    setNote,
    accept: () => answer.mutate(() => branchMovesApi.accept(moveId, toNoteOrNull(note))),
    decline: () => answer.mutate(() => branchMovesApi.decline(moveId, note.trim())),
    cancel: () => answer.mutate(() => branchMovesApi.cancel(moveId)),
    error: answer.error,
    isBusy: answer.isPending,
  };
}
