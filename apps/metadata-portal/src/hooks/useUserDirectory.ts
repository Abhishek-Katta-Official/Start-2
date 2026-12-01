import { useQueries, useQuery } from '@tanstack/react-query';
import { bureauApi, profilesApi, usersApi } from '@matrimony/api-client';
import { mapUserNames } from '../mappers/userMapper';

export function useUserDirectory() {
  const users = useQuery({ queryKey: ['users'], queryFn: usersApi.list });
  const profiles = useQuery({ queryKey: ['staff', 'profiles'], queryFn: profilesApi.listAll });
  const branches = useQuery({ queryKey: ['branches'], queryFn: bureauApi.listBranches });
  const matchmakers = useQueries({ queries: (branches.data ?? []).map((branch) => ({ queryKey: ['matchmakers', branch.id], queryFn: () => bureauApi.listMatchmakers(branch.id) })) });
  return { users, names: mapUserNames(profiles.data, matchmakers.flatMap((query) => query.data ?? [])) };
}
