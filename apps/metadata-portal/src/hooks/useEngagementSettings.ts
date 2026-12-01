import { useQuery } from '@tanstack/react-query';
import { interestsApi, shortlistsApi } from '@matrimony/api-client';

export function useEngagementSettings() {
  const interest = useQuery({ queryKey: ['engagement', 'interest-settings'], queryFn: interestsApi.readSettings });
  const shortlist = useQuery({ queryKey: ['engagement', 'shortlist-settings'], queryFn: shortlistsApi.readSettings });
  return { interest: interest.data, shortlist: shortlist.data, isPending: interest.isPending || shortlist.isPending, error: interest.error ?? shortlist.error };
}
