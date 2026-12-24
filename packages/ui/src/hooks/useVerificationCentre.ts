import { useQuery, useQueryClient } from '@tanstack/react-query';
import { verificationKeys, type VerificationWorkspaceApi } from '@matrimony/api-client';

export function useVerificationCentre(api: VerificationWorkspaceApi, cacheKey: string) {
  const client = useQueryClient();
  const centre = useQuery({ queryKey: verificationKeys.centre(cacheKey), queryFn: api.open });
  const refresh = () => Promise.all([client.invalidateQueries({ queryKey: verificationKeys.centre(cacheKey) }), client.invalidateQueries({ queryKey: ['profile-workspace', cacheKey] })]);
  return { centre, refresh };
}
