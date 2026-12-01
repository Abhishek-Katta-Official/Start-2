import { useMutation } from '@tanstack/react-query';
import { profilesApi } from '@matrimony/api-client';

export function useProfileSearch() {
  return useMutation({ mutationFn: profilesApi.search });
}
