import { useMutation, useQueryClient } from '@tanstack/react-query';
import { matchingApi } from '@matrimony/api-client';

export function useOverrideMutations(memberUserId: string) {
  const queryClient = useQueryClient();
  const refresh = () => queryClient.invalidateQueries({ queryKey: ['curation', memberUserId] });
  const add = useMutation({ mutationFn: matchingApi.addOverride, onSuccess: refresh });
  const remove = useMutation({ mutationFn: matchingApi.removeOverride, onSuccess: refresh });
  return { add, remove };
}
