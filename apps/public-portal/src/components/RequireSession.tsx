import { Redirect } from 'expo-router';
import { useSession } from '@matrimony/api-client';
import type { RequireSessionProps } from '../types/RequireSessionProps';

export function RequireSession({ children }: RequireSessionProps) {
  const session = useSession();
  return session ? <>{children}</> : <Redirect href="/sign-in" />;
}
