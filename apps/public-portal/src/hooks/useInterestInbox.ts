import { useQuery } from '@tanstack/react-query';
import { interestsApi } from '@matrimony/api-client';
import { useInterestActions } from './useInterestActions';

export function useInterestInbox() {
  const inbox = useQuery({ queryKey: ['interests', 'me'], queryFn: () => interestsApi.readInbox() });
  return { inbox, ...useInterestActions() };
}
