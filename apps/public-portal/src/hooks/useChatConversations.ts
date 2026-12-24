import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { router, type Href } from 'expo-router';
import { chatApi, chatKeys, interestsApi, useRealtimeAwareInterval, type Conversation } from '@matrimony/api-client';
import { listConnectionsWithoutChat } from '../helpers/listConnectionsWithoutChat';
import { toNameDirectory } from '../helpers/toNameDirectory';
import { useChatListRealtime } from './useChatListRealtime';

export function useChatConversations() {
  const queryClient = useQueryClient();
  useChatListRealtime();
  const conversations = useQuery({ queryKey: chatKeys.conversations(), queryFn: () => chatApi.listConversations(), staleTime: 0, refetchInterval: useRealtimeAwareInterval(10_000) });
  const connections = useQuery({ queryKey: ['interests', 'connections'], queryFn: () => interestsApi.listConnections() });
  const open = useMutation({
    mutationFn: (otherUserId: string) => chatApi.openConversation(otherUserId),
    onSuccess: (conversation: Conversation) => queryClient.invalidateQueries({ queryKey: chatKeys.all }).then(() => router.push(`/chat/${conversation.id}` as Href)),
  });
  return {
    conversations,
    open,
    names: toNameDirectory(connections.data),
    startable: listConnectionsWithoutChat(connections.data, conversations.data),
    error: open.error ?? conversations.error ?? connections.error,
  };
}
