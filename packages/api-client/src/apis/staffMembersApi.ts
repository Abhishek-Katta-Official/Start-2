import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { MemberAccount } from '../types/MemberAccount';
import type { MyProfile } from '../types/MyProfile';
import type { PartnerPreference } from '../types/PartnerPreference';
import type { ProfileSectionKey } from '../types/ProfileSectionKey';
import type { RegisteredUser } from '../types/RegisteredUser';

const put = (body: object) => ({ method: 'PUT', body: JSON.stringify(body) });

export const staffMembersApi = {
  registerUser: (phoneNumber: string) =>
    requestJson<RegisteredUser>(apiUrl('identity/users'), { method: 'POST', body: JSON.stringify({ phoneNumber }) }),
  listAccounts: () => requestJson<MemberAccount[]>(apiUrl('members')),
  readAccount: (userId: string) => requestJson<MemberAccount>(apiUrl(`members/users/${userId}`)),
  startAccount: (userId: string, profileFor: string) => requestJson<MemberAccount>(apiUrl(`members/users/${userId}`), put({ profileFor })),
  assignBureau: (userId: string, branchId: string, matchmakerId: string) =>
    requestJson<MemberAccount>(apiUrl(`members/users/${userId}/bureau`), put({ branchId, matchmakerId })),
  changeStatus: (userId: string, status: string) => requestJson<MemberAccount>(apiUrl(`members/users/${userId}/status`), put({ status })),
  readProfile: (userId: string) => requestJson<MyProfile>(apiUrl(`profiles/members/${userId}`)),
  saveProfileSection: (userId: string, section: ProfileSectionKey, body: object) =>
    requestJson<MyProfile>(apiUrl(`profiles/members/${userId}/${section}`), put(body)),
  readPreferences: (userId: string) => requestJson<PartnerPreference>(apiUrl(`preferences/members/${userId}`)),
  savePreferences: (userId: string, body: PartnerPreference) => requestJson<PartnerPreference>(apiUrl(`preferences/members/${userId}`), put(body)),
};
