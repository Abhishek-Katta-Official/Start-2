import { useQueryClient } from '@tanstack/react-query';
import { chatKeys } from '@matrimony/api-client';
import { catchUpMessages } from '../helpers/catchUpMessages';

export function useChatThreadRefresh(conversationId: string) {
  const queryClient = useQueryClient();
  const queryKey = chatKeys.conversation(conversationId);
  return {
    catchUp: (upToSequence?: number) => catchUpMessages(queryClient, conversationId, upToSequence),
    refreshConversation: () => queryClient.invalidateQueries({ queryKey, exact: true }),
    refreshThread: () => queryClient.invalidateQueries({ queryKey }),
  };
}
