import { useEffect } from 'react';
import { chatApi, type Conversation } from '@matrimony/api-client';
import { useMarkConversationRead } from './useMarkConversationRead';

const deliveryDebounceMilliseconds = 1_000;

export function useChatReceipts(conversationId: string, conversation: Conversation | undefined, lastSequence: number | undefined) {
  useMarkConversationRead(conversation, lastSequence);
  useEffect(() => {
    if (!lastSequence) return;
    const timer = setTimeout(() => void chatApi.markDelivered(conversationId, lastSequence).catch(() => undefined), deliveryDebounceMilliseconds);
    return () => clearTimeout(timer);
  }, [conversationId, lastSequence]);
}
