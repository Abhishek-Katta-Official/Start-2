import { useMutation, useQueryClient } from '@tanstack/react-query';
import { saveAndActivatePreferences } from '../helpers/saveAndActivatePreferences';

export function useSavePreferences() {
  const queryClient = useQueryClient();
  return useMutation({ mutationFn: saveAndActivatePreferences, onSuccess: (saved) => queryClient.setQueryData(['preferences', 'me'], saved) });
}
