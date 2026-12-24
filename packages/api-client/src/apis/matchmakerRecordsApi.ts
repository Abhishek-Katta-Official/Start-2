import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { CreateMatchmakerRequest } from '../types/CreateMatchmakerRequest';
import type { MatchmakerDeskRecord } from '../types/MatchmakerDeskRecord';
import type { MatchmakerDetailsRequest } from '../types/MatchmakerDetailsRequest';
import type { MatchmakerRecordChange } from '../types/MatchmakerRecordChange';

const url = (path: string) => apiUrl(`matchmakers/desk/records${path}`);

const send = (path: string, method: string, body: object) => requestJson<MatchmakerDeskRecord[]>(url(path), { method, body: JSON.stringify(body) });

export const matchmakerRecordsApi = {
  list: (branchId: string) => requestJson<MatchmakerDeskRecord[]>(url(`?branchId=${branchId}`)),
  listHistory: (matchmakerId: string) => requestJson<MatchmakerRecordChange[]>(url(`/${matchmakerId}/history`)),
  create: (request: CreateMatchmakerRequest) => send('', 'POST', request),
  update: (matchmakerId: string, request: MatchmakerDetailsRequest & { expectedRevision: number }) => send(`/${matchmakerId}`, 'PUT', request),
  changeStatus: (matchmakerId: string, action: string, reason: string | null, expectedRevision: number) => send(`/${matchmakerId}/${action.toLowerCase()}`, 'POST', { reason, expectedRevision }),
};
