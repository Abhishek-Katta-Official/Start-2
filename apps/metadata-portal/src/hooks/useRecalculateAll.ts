import { useMutation } from '@tanstack/react-query';
import { matchingApi } from '@matrimony/api-client';

export function useRecalculateAll() {
  return useMutation({ mutationFn: matchingApi.recalculateAll });
}
