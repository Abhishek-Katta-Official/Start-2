import { adminToken } from './qaPeople';
import { okApi } from './rawApi';

export interface SearchCandidate {
  candidateUserId: string;
  profileId: string | null;
  displayName: string;
  isContacted: boolean;
  activityBand: string | null;
  [key: string]: unknown;
}

export async function listUserIdsByGender(gender: 'Male' | 'Female') {
  const ids = new Set<string>();
  for (let page = 1; page <= 20; page += 1) {
    const result = await okApi('search/staff/execute', { method: 'POST', token: await adminToken(), body: { mode: 'Basic', page, pageSize: 50, filters: [{ fieldCode: 'GENDER', values: [gender] }] } });
    for (const item of result.results as SearchCandidate[]) ids.add(item.candidateUserId);
    if (page >= result.totalPages) break;
  }
  return ids;
}

export async function searchAll(path: string, token: string, body: Record<string, unknown>) {
  const items: SearchCandidate[] = [];
  let first: any = null;
  for (let page = 1; page <= 10; page += 1) {
    const result = await okApi(path, { method: 'POST', token, body: { ...body, page, pageSize: 50 } });
    first ??= result;
    items.push(...(result.results as SearchCandidate[]));
    if (page >= result.totalPages) break;
  }
  return { first, items };
}
