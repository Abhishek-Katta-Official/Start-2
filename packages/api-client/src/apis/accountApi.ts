import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { AccountContact } from '../types/AccountContact';
import type { CurrentUser } from '../types/CurrentUser';
import type { EffectivePermissions } from '../types/EffectivePermissions';
import type { SessionInfo } from '../types/SessionInfo';
import type { VerificationChallenge } from '../types/VerificationChallenge';

const send = (method: string, body?: object) => ({ method, body: body ? JSON.stringify(body) : undefined });

export const accountApi = {
  update: (displayName: string) => requestJson<CurrentUser>(apiUrl('identity/me'), send('PATCH', { displayName })),
  listContacts: () => requestJson<AccountContact[]>(apiUrl('identity/me/contacts')),
  addContact: (identifier: string) => requestJson<VerificationChallenge>(apiUrl('identity/me/contacts'), send('POST', { identifier })),
  verifyContact: (challengeId: string, code: string) => requestJson<AccountContact[]>(apiUrl('identity/me/contacts/verify'), send('POST', { challengeId, code })),
  makePrimary: (contactId: string) => requestJson<AccountContact[]>(apiUrl(`identity/me/contacts/${contactId}/primary`), send('PUT')),
  removeContact: (contactId: string) => requestJson<AccountContact[]>(apiUrl(`identity/me/contacts/${contactId}`), send('DELETE')),
  listSessions: () => requestJson<SessionInfo[]>(apiUrl('identity/me/sessions')),
  revokeSession: (sessionId: string) => requestJson<SessionInfo[]>(apiUrl(`identity/me/sessions/${sessionId}`), send('DELETE')),
  readPermissions: () => requestJson<EffectivePermissions>(apiUrl('identity/me/permissions')),
};
