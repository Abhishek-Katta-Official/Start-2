import { useState } from 'react';
import type { SearchResult } from '@matrimony/api-client';
import { rejectWithCode } from '../helpers/rejectWithCode';
import type { SearchRunState } from '../types/SearchRunState';
import { useAsyncAction } from './useAsyncAction';

export function useSearchExecution() {
  const [state, setState] = useState<SearchRunState | null>(null);
  const [errorCode, setErrorCode] = useState<string | null>(null);
  const action = useAsyncAction();
  const run = (load: (page: number) => Promise<SearchResult>, page = 1) =>
    action.run(() => load(page).then((result) => setState({ result, load })).catch((caught: unknown) => rejectWithCode(caught, setErrorCode)));
  const goToPage = (page: number) => (state ? run(state.load, page) : Promise.resolve());
  return { result: state?.result ?? null, errorCode: action.error ? errorCode : null, action, run, goToPage };
}
