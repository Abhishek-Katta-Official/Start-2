import { useState } from 'react';
import { memberManagementApi, type MemberAccessGrant } from '@matrimony/api-client';
import { emptyGrant, mapGrantRequest } from '../mappers/memberFormMapper';
import { useFormState } from './useFormState';
import { useMemberChange } from './useMemberChange';
import { useMemberRecords } from './useMemberRecords';

export function useAccessGrants(memberId: string) {
  const grants = useMemberRecords(memberId, 'grants', memberManagementApi.listGrants);
  const [selected, setSelected] = useState<MemberAccessGrant | null>(null);
  const form = useFormState(emptyGrant);
  const change = useMemberChange();
  return {
    grants, selected, setSelected, form, change,
    grant: () => change.run(() => memberManagementApi.grantAccess(memberId, mapGrantRequest(form.values))),
    revoke: (grant: MemberAccessGrant) => change.run(() => memberManagementApi.revokeGrant(memberId, grant.id).then(() => setSelected(null))),
  };
}
