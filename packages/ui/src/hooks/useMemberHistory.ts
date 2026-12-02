import { memberManagementApi } from '@matrimony/api-client';
import { useMemberRecords } from './useMemberRecords';

export function useMemberHistory(memberId: string) {
  const history = useMemberRecords(memberId, 'status-history', memberManagementApi.listStatusHistory);
  const registration = useMemberRecords(memberId, 'registration', memberManagementApi.readRegistration);
  const merges = useMemberRecords(memberId, 'merges', memberManagementApi.listMerges);
  return { history, registration, merges };
}
