import { QueryClient } from '@tanstack/react-query';
import { clearQueriesWhenUserChanges } from '@matrimony/api-client';

export const queryClient = clearQueriesWhenUserChanges(
  new QueryClient({
    defaultOptions: {
      queries: { retry: 1, staleTime: 30_000 },
    },
  }),
);
