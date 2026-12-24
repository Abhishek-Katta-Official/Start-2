import type { ChatMessage, ChatMessagePage } from '@matrimony/api-client';
import type { ChatDeliveryState } from './ChatDeliveryState';

export interface ChatMessageListProps {
  page: ChatMessagePage | undefined;
  onDelete: (messageId: string) => void;
  deliveryStateOf: (message: ChatMessage) => ChatDeliveryState | undefined;
}
