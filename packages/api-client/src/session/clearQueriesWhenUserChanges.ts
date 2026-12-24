import type { QueryClient } from '@tanstack/react-query';
import { sessionStore } from './sessionStore';

const readUserId = () => sessionStore.read()?.user.userId ?? null;

export const clearQueriesWhenUserChanges = (client: QueryClient): QueryClient => {
  let lastUserId = readUserId();
  sessionStore.subscribe(() => {
    if (lastUserId && lastUserId !== readUserId()) client.clear();
    lastUserId = readUserId();
  });
  return client;
};
