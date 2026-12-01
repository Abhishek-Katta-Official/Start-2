import { Redirect } from 'expo-router';
import { useSession } from '@matrimony/api-client';
import { Notice } from '@matrimony/ui';
import type { RequirePlatformAdminProps } from '../types/RequirePlatformAdminProps';

export function RequirePlatformAdmin({ children }: RequirePlatformAdminProps) {
  const session = useSession();
  return !session ? (
    <Redirect href="/sign-in" />
  ) : session.user.role !== 'PlatformAdmin' ? (
    <Notice tone="warning" title="Platform admins only" message="Sign in with a platform admin account to change matching settings." />
  ) : (
    <>{children}</>
  );
}
