import { useQueryClient } from '@tanstack/react-query';
import { identityApi, sessionStore } from '@matrimony/api-client';

export function useSignOutAction(onSignedOut: () => void) {
  const queryClient = useQueryClient();
  return async (isEverywhere = false) => {
    await (isEverywhere ? identityApi.logoutEverywhere() : identityApi.logout()).catch(() => undefined);
    sessionStore.clear();
    queryClient.clear();
    onSignedOut();
  };
}
