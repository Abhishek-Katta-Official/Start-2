import { useCallback, useState } from 'react';
import { describeError } from '../formatting/describeError';
import type { AsyncAction } from '../types/AsyncAction';

export function useAsyncAction(): AsyncAction {
  const [error, setError] = useState<string | null>(null);
  const [isBusy, setIsBusy] = useState(false);
  const run = useCallback(async (action: () => Promise<void>) => {
    setError(null);
    setIsBusy(true);
    await action().catch((caught: unknown) => setError(describeError(caught))).finally(() => setIsBusy(false));
  }, []);
  return { error, isBusy, run };
}
