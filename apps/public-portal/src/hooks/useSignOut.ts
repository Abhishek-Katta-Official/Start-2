import { useQueryClient } from '@tanstack/react-query';
import { router } from 'expo-router';
import { sessionStore } from '@matrimony/api-client';

export function useSignOut() {
  const queryClient = useQueryClient();
  return () => {
    sessionStore.clear();
    queryClient.clear();
    router.replace('/');
  };
}
