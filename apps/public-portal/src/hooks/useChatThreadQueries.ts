import { useQuery, useQueryClient } from '@tanstack/react-query';
import { chatApi, chatKeys, interestsApi, useRealtimeAwareInterval } from '@matrimony/api-client';
import { fetchLatestMessages } from '../helpers/fetchLatestMessages';

const pollIntervalMilliseconds = 4_000;

export function useChatThreadQueries(conversationId: string) {
  const queryClient = useQueryClient();
  const live = { staleTime: 0, refetchInterval: useRealtimeAwareInterval(pollIntervalMilliseconds) };
  return {
    conversation: useQuery({ queryKey: chatKeys.conversation(conversationId), queryFn: () => chatApi.findConversation(conversationId), ...live }),
    messages: useQuery({ queryKey: chatKeys.messages(conversationId), queryFn: () => fetchLatestMessages(queryClient, conversationId), ...live }),
    connections: useQuery({ queryKey: ['interests', 'connections'], queryFn: () => interestsApi.listConnections() }),
  };
}
