import { apiUrl } from '../apiUrl';
import { readProtectedFile } from '../request/readProtectedFile';
import { requestJson } from '../requestJson';
import type { MyProfile } from '../types/MyProfile';
import type { ProfileCard } from '../types/ProfileCard';
import type { ProfileSearchRequest } from '../types/ProfileSearchRequest';
import type { ProfileSearchResponse } from '../types/ProfileSearchResponse';
import type { ProfileSectionKey } from '../types/ProfileSectionKey';
import type { ProfileView } from '../types/ProfileView';
import { createProfileWorkspaceApi } from './createProfileWorkspaceApi';

const mine = createProfileWorkspaceApi('profiles/me');

export const profilesApi = {
  mine,
  forMember: (memberUserId: string) => createProfileWorkspaceApi(`profiles/members/${memberUserId}`),
  readMine: () => mine.read(),
  saveSection: (section: ProfileSectionKey, body: object): Promise<MyProfile> => mine.saveSection(section, body),
  submit: () => mine.submit(),
  view: (profileId: string) => requestJson<ProfileView>(apiUrl(`profiles/${profileId}/view`)),
  search: (body: ProfileSearchRequest) => requestJson<ProfileSearchResponse>(apiUrl('profiles/search'), { method: 'POST', body: JSON.stringify(body) }),
  searchAsStaff: (body: ProfileSearchRequest) =>
    requestJson<ProfileSearchResponse>(apiUrl('profiles/staff-search'), { method: 'POST', body: JSON.stringify(body) }),
  listAll: () => requestJson<ProfileCard[]>(apiUrl('profiles')),
  listReviewQueue: () => requestJson<ProfileCard[]>(apiUrl('profiles/review-queue')),
  approve: (profileId: string) => requestJson<ProfileCard>(apiUrl(`profiles/${profileId}/approve`), { method: 'POST' }),
  reject: (profileId: string, reason: string) =>
    requestJson<ProfileCard>(apiUrl(`profiles/${profileId}/reject`), { method: 'POST', body: JSON.stringify({ reason }) }),
  readFile: (contentPath: string) => readProtectedFile(apiUrl(contentPath)),
};
