import { memberManagementApi } from '@matrimony/api-client';
import { useMemberChange } from './useMemberChange';
import { useMemberRecords } from './useMemberRecords';

export function useMemberConsents(memberId: string) {
  const consents = useMemberRecords(memberId, 'consents', memberManagementApi.listConsents);
  const change = useMemberChange();
  const latest = (type: string) => consents.data?.find((consent) => consent.consentType === type);
  return { consents, change, latest, record: (consentType: string, isGranted: boolean) => change.run(() => memberManagementApi.recordConsent(memberId, { consentType, isGranted })) };
}
