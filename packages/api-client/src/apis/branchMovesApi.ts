import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { BranchMove } from '../types/BranchMove';
import type { BranchMoveRequest } from '../types/BranchMoveRequest';
import type { MemberBranchMove } from '../types/MemberBranchMove';

const post = (path: string, body?: object) => requestJson<BranchMove>(apiUrl(`branches/transfers${path}`), { method: 'POST', body: body ? JSON.stringify(body) : undefined });

const forMember = (memberUserId?: string) => (memberUserId ? `?memberUserId=${memberUserId}` : '');

export const branchMovesApi = {
  list: (isOpenOnly: boolean) => requestJson<BranchMove[]>(apiUrl(`branches/transfers?openOnly=${isOpenOnly}`)),
  request: (request: BranchMoveRequest) => post('', request),
  accept: (moveId: string, note: string | null) => post(`/${moveId}/accept`, { note }),
  decline: (moveId: string, note: string) => post(`/${moveId}/decline`, { note }),
  cancel: (moveId: string) => post(`/${moveId}/cancel`),
  listForMember: (memberUserId?: string) => requestJson<MemberBranchMove[]>(apiUrl(`branches/transfers/mine${forMember(memberUserId)}`)),
  refuse: (moveId: string, memberUserId?: string) => requestJson<MemberBranchMove[]>(apiUrl(`branches/transfers/mine/${moveId}/refuse${forMember(memberUserId)}`), { method: 'POST' }),
};
