import type { ChatMessage } from '@matrimony/api-client';

export function findNewestIncomingSequence(messages: ChatMessage[], openedAtSequence: number): number | null {
  const incoming = messages.filter((message) => !message.isMine && message.sequence > openedAtSequence);
  return incoming.at(-1)?.sequence ?? null;
}
