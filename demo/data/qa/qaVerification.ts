import { demoSettings } from '../../support/demoSettings';
import { adminToken, type QaPerson } from './qaPeople';
import { makePng } from './qaPhotos';
import { okApi, rawApi } from './rawApi';

const eicar = ['X5O!P%@AP[4\\PZX54(P^)7CC)7}$', 'EICAR-STANDARD-ANTIVIRUS-TEST-FILE!$H+H*'].join('');

export const certificatePng = () => makePng(420, 300, [235, 228, 205]);

export const infectedPng = () => Buffer.concat([certificatePng(), Buffer.from(eicar, 'ascii')]);

export async function readCentre(person: QaPerson) {
  return okApi('verification/me', { token: await person.token() });
}

export async function requestCheck(person: QaPerson, typeCode: string, hasConsent = true) {
  const type = (await readCentre(person)).types.find((candidate: { code: string }) => candidate.code === typeCode);
  return rawApi('verification/me/cases', { method: 'POST', token: await person.token(), body: { typeCode, hasConsent, policyVersion: type.policyVersion } });
}

export async function uploadEvidence(person: QaPerson, caseId: string, content: Buffer, fileName: string) {
  const form = new FormData();
  form.append('file', new Blob([new Uint8Array(content)]), fileName);
  const response = await fetch(`${demoSettings.apiUrl}/api/verification/me/cases/${caseId}/evidence`, { method: 'POST', headers: { Authorization: `Bearer ${await person.token()}` }, body: form });
  return { status: response.status, body: await response.json() };
}

export async function submitCheck(person: QaPerson, typeCode: string): Promise<string> {
  const id = (await requestCheck(person, typeCode)).body.id as string;
  await uploadEvidence(person, id, certificatePng(), 'certificate.png');
  await okApi(`verification/me/cases/${id}/submit`, { method: 'POST', token: await person.token() });
  return id;
}

export async function readEvidenceStatus(caseId: string, evidenceId: string, token: string) {
  const response = await fetch(`${demoSettings.apiUrl}/api/verification/admin/cases/${caseId}/evidence/${evidenceId}/content`, { headers: { Authorization: `Bearer ${token}` } });
  await response.arrayBuffer();
  return response.status;
}

export async function decideCheck(caseId: string, decision: string, reasonCode: string | null = null) {
  const token = await adminToken();
  const file = await okApi(`verification/admin/cases/${caseId}/claim`, { method: 'POST', token });
  for (const evidence of file.evidence) await readEvidenceStatus(caseId, evidence.id, token);
  return rawApi(`verification/admin/cases/${caseId}/decision`, { method: 'POST', token, body: { decision, reasonCode, notes: null } });
}
