import { Redirect } from 'expo-router';
import { ActivityIndicator } from 'react-native';
import { useSession, useSessionRestoring } from '@matrimony/api-client';
import { colors } from '@matrimony/config';
import type { RequireSessionProps } from '../types/RequireSessionProps';

export function RequireSession({ children }: RequireSessionProps) {
  const session = useSession();
  const isRestoring = useSessionRestoring();
  return isRestoring ? <ActivityIndicator color={colors.primary} /> : session ? <>{children}</> : <Redirect href="/sign-in" />;
}
