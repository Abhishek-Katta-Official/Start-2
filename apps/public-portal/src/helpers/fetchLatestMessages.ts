import type { QueryClient } from '@tanstack/react-query';
import { chatApi, chatKeys, type ChatMessagePage } from '@matrimony/api-client';
import { mergeMessagesBySequence } from './mergeMessagesBySequence';

const latestMessagesLimit = 50;

export async function fetchLatestMessages(queryClient: QueryClient, conversationId: string): Promise<ChatMessagePage> {
  const latest = await chatApi.listMessages(conversationId, { limit: latestMessagesLimit });
  return mergeMessagesBySequence(queryClient.getQueryData<ChatMessagePage>(chatKeys.messages(conversationId)), latest);
}
