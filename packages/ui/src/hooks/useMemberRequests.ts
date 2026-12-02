import { useState } from 'react';
import { memberManagementApi, type MemberDeletionRequest } from '@matrimony/api-client';
import { emptyReason, toReasonCode } from '../mappers/memberFormMapper';
import { useFormState } from './useFormState';
import { useMemberChange } from './useMemberChange';
import { useMemberRecords } from './useMemberRecords';

export function useMemberRequests(memberId: string) {
  const requests = useMemberRecords(memberId, 'deletion-requests', memberManagementApi.listDeletionRequests);
  const [selected, setSelected] = useState<MemberDeletionRequest | null>(null);
  const form = useFormState({ ...emptyReason, kind: 'Close' });
  const change = useMemberChange();
  return {
    requests, selected, setSelected, form, change,
    request: () => change.run(() => memberManagementApi.requestDeletion(memberId, { requestType: form.values.kind, reasonCode: toReasonCode(form.values.reasonCode), remarks: form.values.remarks || null })),
    review: (request: MemberDeletionRequest, decision: string) => change.run(() => memberManagementApi.reviewDeletion(memberId, request.id, { decision, remarks: form.values.remarks || null }).then(() => setSelected(null))),
  };
}
