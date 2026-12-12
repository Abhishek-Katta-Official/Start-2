import { randomUUID } from 'node:crypto';
import { callApi } from '../data/callApi';
import { signInByPhone } from '../data/signInByPhone';

interface InterestItem {
  id: string;
  otherUserId: string;
  status: string;
}

interface ConversationItem {
  id: string;
  otherMemberUserId: string;
}

async function readUserId(phone: string) {
  return (await signInByPhone(phone)).user.userId;
}

export async function acceptInterestFrom(partnerPhone: string, senderPhone: string) {
  const senderId = await readUserId(senderPhone);
  const { accessToken } = await signInByPhone(partnerPhone);
  const inbox = await callApi<{ received: InterestItem[] }>('interests', { token: accessToken });
  const interest = inbox.received.find((item) => item.otherUserId === senderId && item.status === 'Pending');
  if (!interest) throw new Error(`No pending interest from ${senderPhone} for ${partnerPhone}.`);
  await callApi(`interests/${interest.id}/accept`, { method: 'POST', token: accessToken, body: {} });
}

export async function replyInChatWith(partnerPhone: string, senderPhone: string, text: string) {
  const senderId = await readUserId(senderPhone);
  const { accessToken } = await signInByPhone(partnerPhone);
  const conversations = await callApi<ConversationItem[]>('chat/conversations', { token: accessToken });
  const conversation = conversations.find((item) => item.otherMemberUserId === senderId);
  if (!conversation) throw new Error(`No conversation between ${partnerPhone} and ${senderPhone}.`);
  await callApi(`chat/conversations/${conversation.id}/messages`, { method: 'POST', token: accessToken, body: { clientMessageId: randomUUID(), text } });
}

export async function readProfileNumber(phone: string) {
  const { accessToken } = await signInByPhone(phone);
  return (await callApi<{ profileNumber: string }>('profiles/me', { token: accessToken })).profileNumber;
}
