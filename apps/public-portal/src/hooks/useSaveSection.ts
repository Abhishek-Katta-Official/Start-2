import { useMutation, useQueryClient } from '@tanstack/react-query';
import { profilesApi, type ProfileSectionKey } from '@matrimony/api-client';

export function useSaveSection(section: ProfileSectionKey) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (body: object) => profilesApi.saveSection(section, body),
    onSuccess: (profile) => queryClient.setQueryData(['profile', 'me'], profile),
  });
}
