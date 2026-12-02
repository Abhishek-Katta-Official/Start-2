import { useQuery } from '@tanstack/react-query';
import { memberKeys, memberManagementApi } from '@matrimony/api-client';

export function useMemberDetails(memberId: string) {
  return useQuery({ queryKey: memberKeys.details(memberId), queryFn: () => memberManagementApi.read(memberId), enabled: Boolean(memberId) });
}
