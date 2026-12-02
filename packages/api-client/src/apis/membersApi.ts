import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { DuplicateCheck } from '../types/DuplicateCheck';
import type { MemberAccount } from '../types/MemberAccount';
import type { MemberDetails } from '../types/MemberDetails';
import type { MemberOptions } from '../types/MemberOptions';
import type { MemberUserLink } from '../types/MemberUserLink';
import type { MyMembership } from '../types/MyMembership';
import type { RegisterMemberRequest } from '../types/RegisterMemberRequest';

const send = (method: string, body: object) => ({ method, body: JSON.stringify(body) });

export const membersApi = {
  readMine: () => requestJson<MemberAccount>(apiUrl('members/me')),
  start: (profileFor: string) => requestJson<MemberAccount>(apiUrl('members/me'), send('PUT', { profileFor })),
  choosePath: (path: 'SelfService' | 'Assisted') => requestJson<MemberAccount>(apiUrl('members/me/path'), send('PUT', { path })),
  assignBureau: (branchId: string, matchmakerId: string) => requestJson<MemberAccount>(apiUrl('members/me/bureau'), send('PUT', { branchId, matchmakerId })),
  listAssigned: (matchmakerId: string) => requestJson<MemberAccount[]>(apiUrl(`members/assigned?matchmakerId=${encodeURIComponent(matchmakerId)}`)),
  listMyMemberships: () => requestJson<MyMembership[]>(apiUrl('members/me/memberships')),
  register: (body: RegisterMemberRequest) => requestJson<MemberDetails>(apiUrl('members'), send('POST', body)),
  checkDuplicates: (body: { memberUserId?: string | null; externalMemberReference?: string | null; memberNumber?: string | null }) =>
    requestJson<DuplicateCheck>(apiUrl('members/duplicates/check'), send('POST', body)),
  acceptInvitation: (code: string) => requestJson<MemberUserLink>(apiUrl('members/invitations/accept'), send('POST', { code })),
  readOptions: () => requestJson<MemberOptions>(apiUrl('members/options')),
};
