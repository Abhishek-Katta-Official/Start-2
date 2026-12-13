import { callApi } from './callApi';
import type { DemoMember } from './DemoMember';
import { ignoreWhen } from './ignoreWhen';
import { mapPartnerPreference } from './mapPartnerPreference';
import { mapProfileSections } from './mapProfileSections';
import { signInByPhone } from './signInByPhone';
import { uploadDemoPhoto } from './uploadDemoPhoto';

interface ProfileState {
  id: string;
  status: string;
}

const consents = [
  { consentType: 'Terms', isGranted: true },
  { consentType: 'Privacy', isGranted: true },
  { consentType: 'Marketing', isGranted: false },
];

async function ensureMember(token: string) {
  const existing = await callApi('members/me', { token }).catch(ignoreWhen([404]));
  if (!existing) await callApi('members', { method: 'POST', token, body: { registrationKind: 'Self', profileFor: 'Myself', consents } });
}

async function fillProfile(token: string, member: DemoMember, adminToken: string) {
  for (const [section, body] of Object.entries(mapProfileSections(member))) await callApi(`profiles/me/${section}`, { method: 'PUT', token, body });
  await callApi('preferences/me', { method: 'PUT', token, body: mapPartnerPreference(member) });
  await callApi('preferences/me/activate', { method: 'POST', token, body: { confirmExclusions: true } }).catch(ignoreWhen([400, 409]));
  await uploadDemoPhoto(token, adminToken, Number(member.phone.slice(-1)));
  return callApi<ProfileState>('profiles/me/submit', { method: 'POST', token });
}

export async function seedMember(adminToken: string, member: DemoMember) {
  const { accessToken } = await signInByPhone(member.phone);
  await ensureMember(accessToken);
  const profile = await callApi<ProfileState>('profiles/me', { token: accessToken }).catch(ignoreWhen([404]));
  if (profile) await uploadDemoPhoto(accessToken, adminToken, Number(member.phone.slice(-1)));
  if (profile?.status === 'Published') return `${member.firstName} ${member.lastName} already published, photos ready`;
  const submitted = profile?.status === 'Submitted' ? profile : await fillProfile(accessToken, member, adminToken);
  await callApi(`profiles/${submitted.id}/approve`, { method: 'POST', token: adminToken });
  return `${member.firstName} ${member.lastName} (${member.gender}, ${member.city}, ${member.phone}) published`;
}
