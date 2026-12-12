import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { ConsentPurpose } from '../types/ConsentPurpose';
import type { ConsentRecord } from '../types/ConsentRecord';
import type { MemberBlock } from '../types/MemberBlock';
import type { PrivacyPreferences } from '../types/PrivacyPreferences';
import type { PrivacyPreferencesRequest } from '../types/PrivacyPreferencesRequest';

const privacyUrl = (path: string) => apiUrl(`privacy-safety${path}`);
const send = (method: string, body?: object) => ({ method, body: body ? JSON.stringify(body) : undefined });

export const privacySafetyApi = {
  readPreferences: () => requestJson<PrivacyPreferences>(privacyUrl('/preferences')),
  updatePreferences: (request: PrivacyPreferencesRequest) => requestJson<PrivacyPreferences>(privacyUrl('/preferences'), send('PUT', request)),
  listBlocks: () => requestJson<MemberBlock[]>(privacyUrl('/blocks')),
  unblock: (blockedUserId: string) => requestJson<null>(privacyUrl(`/blocks/${encodeURIComponent(blockedUserId)}`), send('DELETE')),
  listConsents: () => requestJson<ConsentRecord[]>(privacyUrl('/consents')),
  listPurposes: () => requestJson<ConsentPurpose[]>(privacyUrl('/consents/purposes')),
  withdrawConsent: (recordId: string) => requestJson<ConsentRecord>(privacyUrl(`/consents/${encodeURIComponent(recordId)}/withdraw`), send('POST')),
};
