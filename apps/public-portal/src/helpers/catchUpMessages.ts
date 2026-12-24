import type { QueryClient } from '@tanstack/react-query';
import { chatApi, chatKeys, type ChatMessagePage } from '@matrimony/api-client';
import { mergeMessagesBySequence } from './mergeMessagesBySequence';

const catchUpLimit = 100;

const reloadMessages = (queryClient: QueryClient, conversationId: string) => queryClient.invalidateQueries({ queryKey: chatKeys.messages(conversationId) });

async function appendMessagesAfter(queryClient: QueryClient, conversationId: string, after: number) {
  const incoming = await chatApi.listMessages(conversationId, { after, limit: catchUpLimit });
  if (incoming.messages.length === catchUpLimit) await reloadMessages(queryClient, conversationId);
  else queryClient.setQueryData<ChatMessagePage>(chatKeys.messages(conversationId), (latest) => mergeMessagesBySequence(latest, incoming));
}

export async function catchUpMessages(queryClient: QueryClient, conversationId: string, upToSequence = Number.MAX_SAFE_INTEGER) {
  const held = queryClient.getQueryData<ChatMessagePage>(chatKeys.messages(conversationId));
  const heldSequence = held?.messages.at(-1)?.sequence ?? 0;
  if (!held) await reloadMessages(queryClient, conversationId);
  else if (heldSequence < upToSequence) await appendMessagesAfter(queryClient, conversationId, heldSequence).catch(() => reloadMessages(queryClient, conversationId));
}
