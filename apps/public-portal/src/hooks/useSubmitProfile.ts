import { useMutation, useQueryClient } from '@tanstack/react-query';
import { router } from 'expo-router';
import { profilesApi, type MyProfile } from '@matrimony/api-client';

export function useSubmitProfile() {
  const queryClient = useQueryClient();
  const onSuccess = (submitted: MyProfile) => {
    queryClient.setQueryData(['profile', 'me'], submitted);
    router.navigate('/profile');
  };
  return useMutation({ mutationFn: profilesApi.submit, onSuccess });
}
