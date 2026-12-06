import type { Conversation } from '@matrimony/api-client';

export interface ConversationCardProps {
  conversation: Conversation;
  name: string;
  onOpen: (conversationId: string) => void;
}
