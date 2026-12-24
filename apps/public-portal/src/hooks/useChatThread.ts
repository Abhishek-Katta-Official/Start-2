import type { ChatMessage } from '@matrimony/api-client';
import { readDeliveryState } from '../helpers/readDeliveryState';
import { toNameDirectory } from '../helpers/toNameDirectory';
import { useChatReceipts } from './useChatReceipts';
import { useChatThreadActions } from './useChatThreadActions';
import { useChatThreadQueries } from './useChatThreadQueries';
import { useChatThreadRealtime } from './useChatThreadRealtime';

export function useChatThread(conversationId: string) {
  const { conversation, messages, connections } = useChatThreadQueries(conversationId);
  const actions = useChatThreadActions(conversationId);
  useChatThreadRealtime(conversationId);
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
