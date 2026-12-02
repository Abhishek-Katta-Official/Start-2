import { useQueryClient } from '@tanstack/react-query';
import { useCallback } from 'react';
import { useAsyncAction } from './useAsyncAction';

export function useMemberChange() {
  const queryClient = useQueryClient();
  const action = useAsyncAction();
  const run = useCallback((change: () => Promise<unknown>) => action.run(() => change().then(() => queryClient.invalidateQueries())), [action, queryClient]);
  return { error: action.error, isBusy: action.isBusy, run };
}
