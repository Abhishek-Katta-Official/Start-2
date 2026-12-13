import type { QaPerson } from './qaPeople';
import { okApi, rawApi } from './rawApi';

export interface QaInterest {
  id: string;
  status: string;
  direction: string;
  otherUserId: string;
  availableActions: string[];
  connectionId: string | null;
}

export interface QaInterestDetail {
  interest: QaInterest;
  messages: { messageType: string; text: string; reasonCode: string | null }[];
  replyMessage: string | null;
  declineReasonCode: string | null;
  connection: { id: string } | null;
}

export async function sendInterest(sender: QaPerson, receiver: QaPerson, message = 'Hello from the QA run.') {
  return (await okApi<QaInterestDetail>('interests', { method: 'POST', token: await sender.token(), body: { receiverUserId: receiver.userId, message } })).interest;
}

export async function actOnInterest(actor: QaPerson, interestId: string, action: 'accept' | 'decline' | 'withdraw', body: Record<string, unknown> = {}) {
  return (await okApi<QaInterestDetail>(`interests/${interestId}/${action}`, { method: 'POST', token: await actor.token(), body })).interest;
}

export async function readInterestDetail(viewer: QaPerson, interestId: string) {
  return okApi<QaInterestDetail>(`interests/${interestId}`, { token: await viewer.token() });
}

export async function findReceived(receiver: QaPerson, sender: QaPerson) {
  const inbox = await okApi<{ received: QaInterest[] }>('interests', { token: await receiver.token() });
  return inbox.received.find((item) => item.otherUserId === sender.userId);
}

export async function connect(sender: QaPerson, receiver: QaPerson) {
  const sent = await sendInterest(sender, receiver);
  const accepted = await actOnInterest(receiver, sent.id, 'accept');
  return { interestId: sent.id, connectionId: accepted.connectionId };
}

export async function closeConnection(actor: QaPerson, connectionId: string) {
  return rawApi(`interests/connections/${connectionId}/close`, { method: 'POST', token: await actor.token(), body: { reason: 'QA closes the connection' } });
}
