import { useMutation, useQueryClient } from '@tanstack/react-query';
import { useState } from 'react';
import { membersApi } from '@matrimony/api-client';

export function useInvitationAcceptance() {
  const queryClient = useQueryClient();
  const [code, setCode] = useState('');
  const accept = useMutation({ mutationFn: () => membersApi.acceptInvitation(code), onSuccess: () => queryClient.invalidateQueries() });
  return { code, setCode, accept };
}
