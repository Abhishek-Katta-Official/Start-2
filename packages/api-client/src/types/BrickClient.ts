import type { EntityResponse } from './EntityResponse';
import type { StatisticsResponse } from './StatisticsResponse';

export interface BrickClient {
  list: () => Promise<EntityResponse[]>;
  find: (id: string) => Promise<EntityResponse>;
  create: () => Promise<EntityResponse>;
  calculateStatistics: () => Promise<StatisticsResponse>;
}
