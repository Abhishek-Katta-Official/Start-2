import { useQueries } from '@tanstack/react-query';
import { interestsApi } from '@matrimony/api-client';

const maximumMembers = 25;

export function useInterestsToAnswer(memberUserIds: string[]) {
  const inboxes = useQueries({ queries: memberUserIds.slice(0, maximumMembers).map((userId) => ({ queryKey: ['assisted-interests', userId], queryFn: () => interestsApi.readInbox(userId) })) });
  return inboxes.reduce((total, inbox) => total + (inbox.data?.received.filter((interest) => interest.status === 'Pending').length ?? 0), 0);
}
