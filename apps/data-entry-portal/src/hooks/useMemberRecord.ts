import { useQuery } from '@tanstack/react-query';
import { nullWhenNotFound, staffMembersApi } from '@matrimony/api-client';

export function useMemberRecord(userId: string) {
  const account = useQuery({ queryKey: ['staff', 'account', userId], queryFn: () => staffMembersApi.readAccount(userId).catch(nullWhenNotFound) });
  const profile = useQuery({ queryKey: ['staff', 'profile', userId], queryFn: () => staffMembersApi.readProfile(userId).catch(nullWhenNotFound) });
  const preferences = useQuery({ queryKey: ['staff', 'preferences', userId], queryFn: () => staffMembersApi.readPreferences(userId).catch(nullWhenNotFound) });
  return { account, profile, preferences, isPending: account.isPending || profile.isPending || preferences.isPending };
}
