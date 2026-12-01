import { useQuery } from '@tanstack/react-query';
import { matchingApi } from '@matrimony/api-client';
import { useOverrideMutations } from './useOverrideMutations';

export function useMemberCuration(memberUserId: string) {
  const recommendations = useQuery({ queryKey: ['curation', memberUserId, 'recommendations'], queryFn: () => matchingApi.listForMember(memberUserId) });
  const overrides = useQuery({ queryKey: ['curation', memberUserId, 'overrides'], queryFn: () => matchingApi.listOverrides(memberUserId) });
  const { add, remove } = useOverrideMutations(memberUserId);
  return { recommendations, overrides, add, remove, error: recommendations.error ?? overrides.error ?? add.error ?? remove.error };
}
