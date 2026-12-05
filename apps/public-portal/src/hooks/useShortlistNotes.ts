import { useState } from 'react';
import { useMutation, useQuery } from '@tanstack/react-query';
import { shortlistKeys, shortlistListsApi } from '@matrimony/api-client';
import { useShortlistRefresh } from './useShortlistRefresh';

export function useShortlistNotes(itemId: string) {
  const refresh = useShortlistRefresh();
  const [draft, setDraft] = useState('');
  const notes = useQuery({ queryKey: shortlistKeys.notes(itemId), queryFn: () => shortlistListsApi.listNotes(itemId) });
  const create = useMutation({ mutationFn: () => shortlistListsApi.createNote(itemId, draft.trim()), onSuccess: () => refresh().then(() => setDraft('')) });
  const remove = useMutation({ mutationFn: (noteId: string) => shortlistListsApi.removeNote(noteId), onSuccess: refresh });
  return { notes, draft, setDraft, create, remove, error: notes.error ?? create.error ?? remove.error };
}
