import { useQuery } from '@tanstack/react-query';
import { profilesApi, staffMembersApi } from '@matrimony/api-client';
import { mapDirectory } from '../mappers/memberDirectoryMapper';
import { useBureauDirectory } from './useBureauDirectory';

export function useMemberDirectory() {
  const accounts = useQuery({ queryKey: ['staff', 'accounts'], queryFn: staffMembersApi.listAccounts });
  const profiles = useQuery({ queryKey: ['staff', 'profiles'], queryFn: profilesApi.listAll });
  const bureau = useBureauDirectory();
  return {
    bureau,
    entries: mapDirectory(accounts.data, profiles.data, bureau),
    isPending: accounts.isPending || profiles.isPending,
    error: accounts.error ?? profiles.error,
  };
}
