import { useQuery } from '@tanstack/react-query';
import { matchmakerKeys, type MatchmakerServiceApi } from '@matrimony/api-client';

export function useMatchmakerService(api: MatchmakerServiceApi, cacheKey: string) {
  return useQuery({ queryKey: matchmakerKeys.service(cacheKey), queryFn: api.read });
}
