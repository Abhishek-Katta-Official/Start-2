import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { profilesApi } from '@matrimony/api-client';

export function useReviewQueue() {
  const queryClient = useQueryClient();
  const refresh = () => queryClient.invalidateQueries({ queryKey: ['review-queue'] });
  const queue = useQuery({ queryKey: ['review-queue'], queryFn: profilesApi.listReviewQueue });
  const approve = useMutation({ mutationFn: profilesApi.approve, onSuccess: refresh });
  const reject = useMutation({ mutationFn: ({ id, reason }: { id: string; reason: string }) => profilesApi.reject(id, reason), onSuccess: refresh });
  return { queue, approve, reject };
}
