import { useQuery } from '@tanstack/react-query';
import { useState } from 'react';
import { memberKeys, memberManagementApi, type MemberDeletionRequest } from '@matrimony/api-client';
import { useMemberChange } from '@matrimony/ui';

export function useClosureReviews() {
  const requests = useQuery({ queryKey: memberKeys.administration('closure-reviews'), queryFn: memberManagementApi.listOpenDeletionRequests });
  const [selected, setSelected] = useState<MemberDeletionRequest | null>(null);
  const [remarks, setRemarks] = useState('');
  const change = useMemberChange();
  return { requests, selected, setSelected, remarks, setRemarks, change, decide: (request: MemberDeletionRequest, decision: string) => change.run(() => memberManagementApi.reviewDeletion(request.memberId, request.id, { decision, remarks: remarks || null }).then(() => setSelected(null))) };
}
