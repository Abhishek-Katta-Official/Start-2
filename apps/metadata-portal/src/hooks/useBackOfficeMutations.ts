import { useMutation, useQueryClient } from '@tanstack/react-query';
import { backOfficeApi, type OpenBackOfficeCaseRequest } from '@matrimony/api-client';

export function useBackOfficeMutations() {
  const queryClient = useQueryClient();
  const refresh = () => queryClient.invalidateQueries({ queryKey: ['back-office'] });
  const open = useMutation({ mutationFn: (body: OpenBackOfficeCaseRequest) => backOfficeApi.open(body), onSuccess: refresh });
  const decide = useMutation({ mutationFn: (input: { id: string; decision: 'Approved' | 'Rejected' | 'Flagged'; reason: string }) => backOfficeApi.decide(input.id, input.decision, input.reason), onSuccess: refresh });
  return { open, decide, error: open.error ?? decide.error };
}
