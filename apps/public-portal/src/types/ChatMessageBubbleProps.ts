import type { ChatMessage } from '@matrimony/api-client';

export interface ChatMessageBubbleProps {
  message: ChatMessage;
  onDelete: (messageId: string) => void;
}
