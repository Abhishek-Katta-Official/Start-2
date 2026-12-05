import { useQuery } from '@tanstack/react-query';
import { shortlistKeys, shortlistListsApi } from '@matrimony/api-client';

export function useShortlistTags() {
  return useQuery({ queryKey: shortlistKeys.tags(), queryFn: () => shortlistListsApi.listTags() });
}
