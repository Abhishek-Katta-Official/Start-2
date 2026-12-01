import { useMutation, useQueryClient } from '@tanstack/react-query';
import { saveMemberSources } from '../helpers/saveMemberSources';
import { listChangedSources } from '../mappers/editorValuesMapper';
import type { EditorValues } from '../types/forms/EditorValues';

export function useSaveMember(userId: string, original: EditorValues, values: EditorValues) {
  const queryClient = useQueryClient();
  const changedSources = listChangedSources(original, values);
  const save = useMutation({ mutationFn: () => saveMemberSources(userId, changedSources, values), onSuccess: () => queryClient.invalidateQueries() });
  return { save, hasChanges: changedSources.length > 0 };
}
