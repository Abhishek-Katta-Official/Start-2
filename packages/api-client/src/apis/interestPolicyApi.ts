import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { InterestPolicy } from '../types/InterestPolicy';
import type { InterestPolicyRequest } from '../types/InterestPolicyRequest';

export const interestPolicyApi = {
  list: (scope: string | null = null) => requestJson<InterestPolicy[]>(apiUrl(scope ? `interests/admin/policies?scope=${scope}` : 'interests/admin/policies')),
  create: (body: InterestPolicyRequest) =>
    requestJson<InterestPolicy>(apiUrl('interests/admin/policies'), { method: 'POST', body: JSON.stringify(body) }),
  update: (policyId: string, body: InterestPolicyRequest) =>
    requestJson<InterestPolicy>(apiUrl(`interests/admin/policies/${policyId}`), { method: 'PUT', body: JSON.stringify(body) }),
  publish: (policyId: string) => requestJson<InterestPolicy>(apiUrl(`interests/admin/policies/${policyId}/publish`), { method: 'POST' }),
};
