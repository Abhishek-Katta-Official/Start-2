import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { Shortlist } from '../types/Shortlist';
import type { ShortlistEntryRequest } from '../types/ShortlistEntryRequest';
import type { ShortlistSettings } from '../types/ShortlistSettings';

const memberPath = (memberUserId: string | null) => (memberUserId ? `shortlists/members/${memberUserId}` : 'shortlists');

export const shortlistsApi = {
  read: (memberUserId: string | null = null) => requestJson<Shortlist>(apiUrl(memberPath(memberUserId))),
  add: (body: ShortlistEntryRequest, memberUserId: string | null = null) =>
    requestJson<Shortlist>(apiUrl(memberPath(memberUserId)), { method: 'POST', body: JSON.stringify(body) }),
  remove: (candidateUserId: string, memberUserId: string | null = null) =>
    requestJson<Shortlist>(apiUrl(`${memberPath(memberUserId)}/${candidateUserId}`), { method: 'DELETE' }),
  readSettings: () => requestJson<ShortlistSettings>(apiUrl('shortlists/settings')),
  saveSettings: (body: ShortlistSettings) =>
    requestJson<ShortlistSettings>(apiUrl('shortlists/settings'), { method: 'PUT', body: JSON.stringify(body) }),
};
