import { useQuery } from '@tanstack/react-query';
import { createBrickClient } from '../createBrickClient';
import type { BrickRoute } from '../types/BrickRoute';

export function useBrickList(baseUrl: string, route: BrickRoute) {
  return useQuery({
    queryKey: [route, 'list'],
    queryFn: () => createBrickClient(baseUrl, route).list(),
  });
}
