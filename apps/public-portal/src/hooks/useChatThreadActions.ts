import { useState } from 'react';
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { chatApi, chatKeys } from '@matrimony/api-client';
import { createClientMessageId } from '../helpers/createClientMessageId';

export function useChatThreadActions(conversationId: string) {
  const queryClient = useQueryClient();
  const [draft, setDraft] = useState('');
  const refresh = () => queryClient.invalidateQueries({ queryKey: chatKeys.all });
  const send = useMutation({ mutationFn: (text: string) => chatApi.sendMessage(conversationId, createClientMessageId(), text), onSuccess: () => refresh().then(() => setDraft('')) });
  const remove = useMutation({ mutationFn: (messageId: string) => chatApi.deleteMessage(messageId), onSuccess: refresh });
  return {
    draft,
    setDraft,
    send: () => draft.trim() && send.mutate(draft.trim()),
    isSending: send.isPending,
    remove: remove.mutate,
    close: useMutation({ mutationFn: () => chatApi.close(conversationId, null), onSuccess: refresh }),
    report: useMutation({ mutationFn: (reportType: string) => chatApi.report(conversationId, { messageId: null, reportType, description: null }) }),
    error: send.error ?? remove.error,
  };
}
