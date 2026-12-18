import { useQuery } from '@tanstack/react-query';
import { chatApi, chatKeys, interestsApi, type ChatMessage } from '@matrimony/api-client';
import { readDeliveryState } from '../helpers/readDeliveryState';
import { toNameDirectory } from '../helpers/toNameDirectory';
import { useChatReceipts } from './useChatReceipts';
import { useChatThreadActions } from './useChatThreadActions';

const pollInterval = 4_000;

export function useChatThread(conversationId: string) {
  const conversation = useQuery({ queryKey: chatKeys.conversation(conversationId), queryFn: () => chatApi.findConversation(conversationId), refetchInterval: pollInterval });
  const messages = useQuery({ queryKey: chatKeys.messages(conversationId), queryFn: () => chatApi.listMessages(conversationId, { limit: 50 }), refetchInterval: pollInterval });
  const connections = useQuery({ queryKey: ['interests', 'connections'], queryFn: () => interestsApi.listConnections() });
  const actions = useChatThreadActions(conversationId);
  useChatReceipts(conversationId, conversation.data, messages.data?.lastSequence);
  return {
    ...actions,
    conversation,
    messages,
    deliveryStateOf: (message: ChatMessage) => readDeliveryState(message, conversation.data, messages.data?.messages),
    partnerName: conversation.data ? toNameDirectory(connections.data)[conversation.data.otherMemberUserId] : undefined,
    error: actions.error ?? actions.close.error ?? actions.report.error ?? conversation.error ?? messages.error,
  };
}
