import { Redirect } from 'expo-router';
import { ActivityIndicator } from 'react-native';
import { useSession, useSessionRestoring } from '@matrimony/api-client';
import { colors } from '@matrimony/config';
import type { RequireStaffProps } from '../types/RequireStaffProps';

export function RequireStaff({ children }: RequireStaffProps) {
  const session = useSession();
  const isRestoring = useSessionRestoring();
  return isRestoring ? <ActivityIndicator color={colors.primary} /> : session?.user.isStaff ? <>{children}</> : <Redirect href="/sign-in" />;
}
