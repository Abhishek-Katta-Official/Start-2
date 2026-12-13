import { expect } from '@playwright/test';
import type { QaPerson } from '../qa/qaPeople';
import { searchAll, type SearchCandidate } from '../qa/searchOracle';

export async function searchAsMember(searcher: QaPerson, body: Record<string, unknown> = {}) {
  return (await searchAll('search/me/execute', await searcher.token(), { mode: 'Basic', sort: 'RecentlyJoined', ...body })).items;
}

export async function waitUntilFound(searcher: QaPerson, candidate: QaPerson, body: Record<string, unknown> = {}): Promise<SearchCandidate> {
  let found: SearchCandidate | undefined;
  await expect.poll(async () => {
    found = (await searchAsMember(searcher, body)).find((item) => item.candidateUserId === candidate.userId);
    return Boolean(found);
  }, { timeout: 90_000, intervals: [2_000] }).toBe(true);
  return found!;
}

export async function waitUntilMissing(searcher: QaPerson, candidate: QaPerson, body: Record<string, unknown> = {}) {
  await expect.poll(async () => (await searchAsMember(searcher, body)).some((item) => item.candidateUserId === candidate.userId), { timeout: 90_000, intervals: [2_000] }).toBe(false);
}
