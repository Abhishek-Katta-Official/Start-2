import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { privacySafetyApi, privacySafetyKeys, type PrivacyPreferences } from '@matrimony/api-client';
import { isPrivacyConflict } from '../helpers/isPrivacyConflict';

export function usePrivacyPreferences() {
  const queryClient = useQueryClient();
  const preferences = useQuery({ queryKey: privacySafetyKeys.preferences(), queryFn: () => privacySafetyApi.readPreferences() });
  const save = useMutation({
    mutationFn: privacySafetyApi.updatePreferences,
    onSuccess: (saved: PrivacyPreferences) => queryClient.setQueryData(privacySafetyKeys.preferences(), saved),
    onError: (error) => isPrivacyConflict(error) && queryClient.invalidateQueries({ queryKey: privacySafetyKeys.preferences() }),
  });
  return { preferences, save, isConflict: isPrivacyConflict(save.error) };
}
