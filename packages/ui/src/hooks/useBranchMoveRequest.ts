import { useState } from 'react';
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { branchKeys, branchMovesApi, memberManagementApi, type MemberDetails } from '@matrimony/api-client';

export function useBranchMoveRequest(details: MemberDetails) {
  const client = useQueryClient();
  const [branchId, setBranchId] = useState('');
  const [reason, setReason] = useState('');
  const ask = useMutation({ mutationFn: () => branchMovesApi.request({ memberUserId: details.member.userId, toBranchId: branchId, reason: reason.trim() }), onSuccess: () => client.invalidateQueries({ queryKey: branchKeys.all }) });
  const place = useMutation({ mutationFn: () => memberManagementApi.assignBranch(details.member.id, { branchId, remarks: reason.trim() }), onSuccess: () => client.invalidateQueries() });
  return { branchId, setBranchId, reason, setReason, ask, place, isReady: Boolean(branchId) && reason.trim().length >= 5 };
}
