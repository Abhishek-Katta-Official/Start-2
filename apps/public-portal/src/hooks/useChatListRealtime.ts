import { useQueryClient } from '@tanstack/react-query';
import { chatKeys, realtimeTopics, useRealtimeTopic } from '@matrimony/api-client';
import { useRealtimeConnected } from './useRealtimeConnected';

export function useChatListRealtime() {
  const queryClient = useQueryClient();
  const refresh = () => void queryClient.invalidateQueries({ queryKey: chatKeys.conversations() });
  useRealtimeTopic(realtimeTopics.chatMessageSent, refresh);
  useRealtimeTopic(realtimeTopics.chatConversationChanged, refresh);
  useRealtimeConnected(refresh);
}
