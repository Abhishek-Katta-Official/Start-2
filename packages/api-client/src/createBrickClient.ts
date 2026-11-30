import { requestJson } from './requestJson';
import type { BrickClient } from './types/BrickClient';
import type { BrickRoute } from './types/BrickRoute';
import type { EntityResponse } from './types/EntityResponse';
import type { StatisticsResponse } from './types/StatisticsResponse';

export function createBrickClient(baseUrl: string, route: BrickRoute): BrickClient {
  const routeUrl = `${baseUrl.replace(/\/$/, '')}/api/${route}`;

  return {
    list: () => requestJson<EntityResponse[]>(routeUrl),
    find: (id) => requestJson<EntityResponse>(`${routeUrl}/${encodeURIComponent(id)}`),
    create: () => requestJson<EntityResponse>(routeUrl, { method: 'POST' }),
    calculateStatistics: () => requestJson<StatisticsResponse>(`${routeUrl}/statistics`),
  };
}
