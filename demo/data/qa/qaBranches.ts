import { sriLakshmiTenantId } from '../demoPeople';
import { seedBroker } from '../seedBroker';
import { adminToken, staffToken, type QaPerson } from './qaPeople';
import { qaRun } from './qaRun';
import { okApi, rawApi } from './rawApi';

export interface QaBranch {
  id: string;
  name: string;
  code: string;
}

export interface QaStaff {
  phone: string;
  name: string;
  token: () => Promise<string>;
}

export async function createQaStaff(tag: string, roleCode: string, branchId: string): Promise<QaStaff> {
  const phone = qaRun.nextPhone();
  const name = `${tag}${qaRun.suffix}`;
  await seedBroker(await adminToken(), { phoneNumber: phone, displayName: name, roleCode, tenantId: sriLakshmiTenantId, branchId } as unknown as Parameters<typeof seedBroker>[1]);
  return { phone, name, token: staffToken(phone) };
}

export function describeBranch(tag: string, code: string) {
  return { tenantId: sriLakshmiTenantId, code, name: `${tag} ${qaRun.id}`, kind: 'Local', city: 'Warangal', address: '12 Fort Road', phoneNumber: '+91 870 000 0000', email: null, timeZoneId: 'Asia/Kolkata' };
}

export async function createQaBranch(tag: string, code: string): Promise<QaBranch> {
  const { branch } = await okApi('branches/desk', { method: 'POST', token: await adminToken(), body: describeBranch(tag, code) });
  return { id: branch.id, name: branch.name, code: branch.code };
}

export async function readBranch(branchId: string, token?: string) {
  return okApi(`branches/desk/${branchId}`, { token: token ?? (await adminToken()) });
}

export async function changeBranch(branchId: string, action: 'activate' | 'suspend' | 'close', reason: string | null = 'QA run is finished') {
  const { branch } = await readBranch(branchId);
  return rawApi(`branches/desk/${branchId}/${action}`, { method: 'POST', token: await adminToken(), body: { reason, expectedRevision: branch.revision } });
}

export async function askToMove(member: QaPerson, toBranchId: string, token: string, reason = 'The family moved to another city') {
  return rawApi('branches/transfers', { method: 'POST', token, body: { memberUserId: member.userId, toBranchId, reason } });
}

export async function answerMove(moveId: string, action: 'accept' | 'decline' | 'cancel', token: string, note: string | null = null) {
  return rawApi(`branches/transfers/${moveId}/${action}`, { method: 'POST', token, body: { note } });
}
