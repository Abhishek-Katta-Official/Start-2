import { router } from 'expo-router';
import { useSignOutAction } from '@matrimony/ui';

export function useSignOut() {
  const signOut = useSignOutAction(() => router.replace('/'));
  return () => void signOut(false);
}
