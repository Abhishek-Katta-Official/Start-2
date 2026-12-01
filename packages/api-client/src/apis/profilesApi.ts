import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { MyProfile } from '../types/MyProfile';
import type { ProfileCard } from '../types/ProfileCard';
import type { ProfileSearchRequest } from '../types/ProfileSearchRequest';
import type { ProfileSearchResponse } from '../types/ProfileSearchResponse';
import type { ProfileSectionKey } from '../types/ProfileSectionKey';

export const profilesApi = {
  readMine: () => requestJson<MyProfile>(apiUrl('profiles/me')),
  saveSection: (section: ProfileSectionKey, body: object) =>
    requestJson<MyProfile>(apiUrl(`profiles/me/${section}`), { method: 'PUT', body: JSON.stringify(body) }),
  submit: () => requestJson<MyProfile>(apiUrl('profiles/me/submit'), { method: 'POST' }),
  search: (body: ProfileSearchRequest) => requestJson<ProfileSearchResponse>(apiUrl('profiles/search'), { method: 'POST', body: JSON.stringify(body) }),
  searchAsStaff: (body: ProfileSearchRequest) =>
    requestJson<ProfileSearchResponse>(apiUrl('profiles/staff-search'), { method: 'POST', body: JSON.stringify(body) }),
  listAll: () => requestJson<ProfileCard[]>(apiUrl('profiles')),
  listReviewQueue: () => requestJson<ProfileCard[]>(apiUrl('profiles/review-queue')),
  approve: (profileId: string) => requestJson<ProfileCard>(apiUrl(`profiles/${profileId}/approve`), { method: 'POST' }),
  reject: (profileId: string, reason: string) =>
    requestJson<ProfileCard>(apiUrl(`profiles/${profileId}/reject`), { method: 'POST', body: JSON.stringify({ reason }) }),
};
