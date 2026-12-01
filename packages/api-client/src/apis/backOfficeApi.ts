import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { BackOfficeCase } from '../types/BackOfficeCase';
import type { OpenBackOfficeCaseRequest } from '../types/OpenBackOfficeCaseRequest';

export const backOfficeApi = {
  list: () => requestJson<BackOfficeCase[]>(apiUrl('admin/back-office')),
  open: (body: OpenBackOfficeCaseRequest) => requestJson<BackOfficeCase>(apiUrl('admin/back-office'), { method: 'POST', body: JSON.stringify(body) }),
  decide: (id: string, decision: 'Approved' | 'Rejected' | 'Flagged', reason: string) =>
    requestJson<BackOfficeCase>(apiUrl(`admin/back-office/${id}/${decision}`), { method: 'POST', body: JSON.stringify({ reason }) }),
};
