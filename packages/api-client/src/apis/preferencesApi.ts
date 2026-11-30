import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { PartnerPreference } from '../types/PartnerPreference';

export const preferencesApi = {
  readMine: () => requestJson<PartnerPreference>(apiUrl('preferences/me')),
  saveMine: (body: PartnerPreference) => requestJson<PartnerPreference>(apiUrl('preferences/me'), { method: 'PUT', body: JSON.stringify(body) }),
};
