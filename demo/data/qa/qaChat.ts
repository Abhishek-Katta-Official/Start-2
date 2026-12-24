import type { QaPerson } from './qaPeople';
import { connect } from './qaInterests';
import { okApi } from './rawApi';

export interface QaConversation {
  id: string;
  lastSequence: number;
  counterpartDeliveredSequence: number;
  unreadCount: number;
}

let messageCount = 0;

export async function subscribe(person: QaPerson, planCode = 'PREMIUM') {
  await okApi('subscriptions/me', { method: 'POST', token: await person.token(), body: { planCode, branchId: null, matchmakerId: null } });
}

export async function openChat(first: QaPerson, second: QaPerson) {
  await subscribe(first);
  const { connectionId } = await connect(first, second);
  const deadline = Date.now() + 15_000;
  for (;;) {
    const conversation = await okApi<QaConversation>('chat/conversations', { method: 'POST', token: await first.token(), body: { otherMemberUserId: second.userId } }).catch((error: Error) => error);
    if (!(conversation instanceof Error)) return { conversation, connectionId };
    if (Date.now() > deadline) throw conversation;
    await new Promise((resolve) => setTimeout(resolve, 500));
  }
}

export async function sendChat(sender: QaPerson, conversationId: string, text: string) {
  messageCount += 1;
  return okApi<{ id: string; sequence: number }>(`chat/conversations/${conversationId}/messages`, { method: 'POST', token: await sender.token(), body: { clientMessageId: `qa-${Date.now()}-${messageCount}`, text } });
}

export async function readConversation(person: QaPerson, conversationId: string) {
  return okApi<QaConversation>(`chat/conversations/${conversationId}`, { token: await person.token() });
}
