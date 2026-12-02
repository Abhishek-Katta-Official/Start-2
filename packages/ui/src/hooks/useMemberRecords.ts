import { useQuery } from '@tanstack/react-query';
import { memberKeys } from '@matrimony/api-client';

export function useMemberRecords<TRecord>(memberId: string, kind: string, read: (memberId: string) => Promise<TRecord>, isEnabled = true) {
  return useQuery({ queryKey: memberKeys.records(memberId, kind), queryFn: () => read(memberId), enabled: Boolean(memberId) && isEnabled });
}
