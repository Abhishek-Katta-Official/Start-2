import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { BranchAction } from '../types/BranchAction';
import type { BranchDeskDetail } from '../types/BranchDeskDetail';
import type { BranchDeskItem } from '../types/BranchDeskItem';
import type { CreateBranchRequest } from '../types/CreateBranchRequest';
import type { SaveBranchHoursRequest } from '../types/SaveBranchHoursRequest';
import type { UpdateBranchRequest } from '../types/UpdateBranchRequest';

const send = (path: string, method: string, body: object) => requestJson<BranchDeskDetail>(apiUrl(`branches/desk${path}`), { method, body: JSON.stringify(body) });

export const branchDeskApi = {
  list: () => requestJson<BranchDeskItem[]>(apiUrl('branches/desk')),
  read: (branchId: string) => requestJson<BranchDeskDetail>(apiUrl(`branches/desk/${branchId}`)),
  create: (request: CreateBranchRequest) => send('', 'POST', request),
  update: (branchId: string, request: UpdateBranchRequest) => send(`/${branchId}`, 'PUT', request),
  saveHours: (branchId: string, request: SaveBranchHoursRequest) => send(`/${branchId}/hours`, 'PUT', request),
  changeStatus: (branchId: string, action: BranchAction, reason: string | null, expectedRevision: number) => send(`/${branchId}/${action}`, 'POST', { reason, expectedRevision }),
};
