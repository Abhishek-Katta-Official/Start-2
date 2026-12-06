import type { ChatMessage } from './ChatMessage';

export interface ChatMessagePage {
  messages: ChatMessage[];
  olderCursor: number | null;
  lastSequence: number;
}
