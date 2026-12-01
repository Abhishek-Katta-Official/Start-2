import { useState } from 'react';
import { useMutation, useQuery, useQueryClient, type QueryClient } from '@tanstack/react-query';
import { accountApi, type AccountContact, type VerificationChallenge } from '@matrimony/api-client';

const store = (queryClient: QueryClient) => (contacts: AccountContact[]) => queryClient.setQueryData(['account', 'contacts'], contacts);

export function useAccountContacts() {
  const queryClient = useQueryClient();
  const contacts = useQuery({ queryKey: ['account', 'contacts'], queryFn: accountApi.listContacts });
  const [draft, setDraft] = useState({ identifier: '', code: '', challenge: null as VerificationChallenge | null });
  const add = useMutation({ mutationFn: () => accountApi.addContact(draft.identifier), onSuccess: (challenge) => setDraft({ ...draft, challenge }) });
  const verify = useMutation({ mutationFn: () => accountApi.verifyContact(draft.challenge!.challengeId, draft.code), onSuccess: (list) => { store(queryClient)(list); setDraft({ identifier: '', code: '', challenge: null }); } });
  return { contacts, draft, setDraft, add, verify, change: useMutation({ mutationFn: (input: { id: string; isRemoval: boolean }) => (input.isRemoval ? accountApi.removeContact(input.id) : accountApi.makePrimary(input.id)), onSuccess: store(queryClient) }) };
}
