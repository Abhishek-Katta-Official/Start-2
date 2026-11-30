import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { MemberAccount } from '../types/MemberAccount';

export const membersApi = {
  readMine: () => requestJson<MemberAccount>(apiUrl('members/me')),
  start: (profileFor: string) =>
    requestJson<MemberAccount>(apiUrl('members/me'), { method: 'PUT', body: JSON.stringify({ profileFor }) }),
  choosePath: (path: 'SelfService' | 'Assisted') =>
    requestJson<MemberAccount>(apiUrl('members/me/path'), { method: 'PUT', body: JSON.stringify({ path }) }),
  assignBureau: (branchId: string, matchmakerId: string) =>
    requestJson<MemberAccount>(apiUrl('members/me/bureau'), { method: 'PUT', body: JSON.stringify({ branchId, matchmakerId }) }),
  listAssigned: (matchmakerId: string) =>
    requestJson<MemberAccount[]>(apiUrl(`members/assigned?matchmakerId=${encodeURIComponent(matchmakerId)}`)),
};
