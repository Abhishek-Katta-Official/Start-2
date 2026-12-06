import { useEffect } from 'react';
import { useQueryClient } from '@tanstack/react-query';
import { chatApi, chatKeys, type Conversation } from '@matrimony/api-client';

export function useMarkConversationRead(conversation: Conversation | undefined, lastSequence: number | undefined) {
  const queryClient = useQueryClient();
  const isBehind = !!conversation && !!lastSequence && lastSequence > conversation.lastReadSequence;
  useEffect(() => {
    if (!isBehind || !conversation || !lastSequence) return;
    void chatApi.markRead(conversation.id, lastSequence).then(() => queryClient.invalidateQueries({ queryKey: chatKeys.conversations() }));
  }, [isBehind, conversation, lastSequence, queryClient]);
}
