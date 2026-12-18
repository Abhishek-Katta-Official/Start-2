import type { ChatMessage } from '@matrimony/api-client';
import type { ChatDeliveryState } from './ChatDeliveryState';

export interface ChatMessageBubbleProps {
  message: ChatMessage;
  onDelete: (messageId: string) => void;
  deliveryState?: ChatDeliveryState;
}
