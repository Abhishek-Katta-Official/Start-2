import { useEffect, useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { accountApi, identityApi } from '@matrimony/api-client';

export function useAccountProfile() {
  const queryClient = useQueryClient();
  const me = useQuery({ queryKey: ['account', 'me'], queryFn: identityApi.readCurrentUser });
  const [displayName, setDisplayName] = useState('');
  useEffect(() => setDisplayName(me.data?.displayName ?? ''), [me.data?.displayName]);
  const save = useMutation({ mutationFn: () => accountApi.update(displayName), onSuccess: (user) => queryClient.setQueryData(['account', 'me'], user) });
  return { me, displayName, setDisplayName, save };
}
