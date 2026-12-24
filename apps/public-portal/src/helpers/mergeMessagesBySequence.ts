import type { ChatMessagePage } from '@matrimony/api-client';

const isDetached = (current: ChatMessagePage, incoming: ChatMessagePage) =>
  incoming.messages.length > 0 && incoming.messages[0].sequence > (current.messages.at(-1)?.sequence ?? 0) + 1;

export function mergeMessagesBySequence(current: ChatMessagePage | undefined, incoming: ChatMessagePage): ChatMessagePage {
  if (!current || isDetached(current, incoming)) return incoming;
  const bySequence = new Map([...current.messages, ...incoming.messages].map((message) => [message.sequence, message]));
  const messages = [...bySequence.values()].sort((first, second) => first.sequence - second.sequence);
  return { ...current, messages, lastSequence: Math.max(current.lastSequence, incoming.lastSequence) };
}
