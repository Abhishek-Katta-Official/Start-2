import type { ChatMessage, Conversation } from '@matrimony/api-client';
import type { ChatDeliveryState } from '../types/ChatDeliveryState';

export function readDeliveryState(message: ChatMessage, conversation: Conversation | undefined, messages: ChatMessage[] = []): ChatDeliveryState | undefined {
  const ownMessages = messages.filter((item) => item.isMine && item.status !== 'Deleted');
  if (!conversation || ownMessages[ownMessages.length - 1]?.id !== message.id) return undefined;
  return conversation.counterpartDeliveredSequence >= message.sequence ? 'Delivered' : 'Sent';
}
