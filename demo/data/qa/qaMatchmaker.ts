import { hyderabadBranchId } from '../demoPeople';
import { staffToken, type QaPerson } from './qaPeople';
import { okApi, rawApi } from './rawApi';

export const lakshmi = { id: '0193a000-0000-7000-8000-000000000401', phone: '9000000001', name: 'Lakshmi P.', token: staffToken('9000000001') };
export const kiran = { id: '0193a000-0000-7000-8000-000000000402', phone: '9000000002', name: 'Kiran V.', branchId: '0193a000-0000-7000-8000-000000000302', token: staffToken('9000000002') };

export async function chooseLakshmi(person: QaPerson) {
  return rawApi('members/me/bureau', { method: 'PUT', token: await person.token(), body: { branchId: hyderabadBranchId, matchmakerId: lakshmi.id } });
}

export async function givePermission(person: QaPerson, actions: string[], days = 90) {
  return rawApi('matchmakers/my-service/permission', { method: 'PUT', token: await person.token(), body: { actions, days } });
}

export async function withdrawPermission(person: QaPerson) {
  return rawApi('matchmakers/my-service/permission', { method: 'DELETE', token: await person.token() });
}

export async function readService(person: QaPerson) {
  return okApi('matchmakers/my-service', { token: await person.token() });
}

export async function sendFor(member: QaPerson, receiver: QaPerson, token: string) {
  return rawApi(`interests/members/${member.userId}`, { method: 'POST', token, body: { receiverUserId: receiver.userId, message: 'Sent by the bureau' } });
}

export async function propose(member: QaPerson, candidate: QaPerson, reason = 'Same city, and both families speak Telugu.') {
  return rawApi(`matchmakers/desk/members/${member.userId}/proposals`, { method: 'POST', token: await lakshmi.token(), body: { candidateUserId: candidate.userId, reason } });
}
