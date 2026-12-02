import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { Branch } from '../types/Branch';
import type { Matchmaker } from '../types/Matchmaker';
import type { Tenant } from '../types/Tenant';

export const bureauApi = {
  listBranches: () => requestJson<Branch[]>(apiUrl('branches')),
  listTenants: () => requestJson<Tenant[]>(apiUrl('tenants')),
  listMatchmakers: (branchId: string) => requestJson<Matchmaker[]>(apiUrl(`matchmakers?branchId=${encodeURIComponent(branchId)}`)),
  readMyMatchmakerRecord: () => requestJson<Matchmaker>(apiUrl('matchmakers/me')),
};
