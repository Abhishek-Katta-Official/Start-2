import { useQuery } from '@tanstack/react-query';
import { createBrickClient } from '../createBrickClient';
import type { BrickRoute } from '../types/BrickRoute';

export function useBrickStatistics(baseUrl: string, route: BrickRoute) {
  return useQuery({
    queryKey: [route, 'statistics'],
    queryFn: () => createBrickClient(baseUrl, route).calculateStatistics(),
  });
}
