import { Redirect } from 'expo-router';
import { ActivityIndicator } from 'react-native';
import { useSession, useSessionRestoring } from '@matrimony/api-client';
import { colors } from '@matrimony/config';
import { Notice } from '@matrimony/ui';
import type { RequirePlatformAdminProps } from '../types/RequirePlatformAdminProps';

export function RequirePlatformAdmin({ children }: RequirePlatformAdminProps) {
  const session = useSession();
  const isRestoring = useSessionRestoring();
  return isRestoring ? (
    <ActivityIndicator color={colors.primary} />
  ) : !session ? (
    <Redirect href="/sign-in" />
  ) : session.user.role !== 'PlatformAdmin' ? (
    <Notice tone="warning" title="Platform admins only" message="Sign in with a platform admin account to use the Control Center." />
  ) : (
    <>{children}</>
  );
}
