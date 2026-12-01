import { useQuery } from '@tanstack/react-query';
import { matchingApi } from '@matrimony/api-client';

export function useScoringSettings() {
  return useQuery({ queryKey: ['matching', 'weights'], queryFn: matchingApi.readSettings });
}
