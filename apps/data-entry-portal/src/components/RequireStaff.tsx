import { Redirect } from 'expo-router';
import { useSession } from '@matrimony/api-client';
import type { RequireStaffProps } from '../types/RequireStaffProps';

export function RequireStaff({ children }: RequireStaffProps) {
  const session = useSession();
  return session?.user.isStaff ? <>{children}</> : <Redirect href="/sign-in" />;
}
