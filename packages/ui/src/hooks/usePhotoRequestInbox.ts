import { useQuery } from '@tanstack/react-query';
import { useState } from 'react';
import { profilePhotoRequestsApi, type PhotoAccessRequest, type PhotoRequestDirection, type ProfileWorkspaceApi } from '@matrimony/api-client';
import { toPhotoRequestCall } from '../helpers/toPhotoRequestCall';
import type { PhotoRequestDecision } from '../types/PhotoRequestDecision';
import { useAsyncAction } from './useAsyncAction';

export function usePhotoRequestInbox(api: ProfileWorkspaceApi, cacheKey: string) {
  const [direction, setDirection] = useState<PhotoRequestDirection>('Incoming');
  const [confirmingId, setConfirmingId] = useState<string | null>(null);
  const requests = useQuery({ queryKey: profilePhotoRequestsApi.keys.list(cacheKey, direction), queryFn: () => api.listPhotoRequests(direction) });
  const action = useAsyncAction();
  const decide = (request: PhotoAccessRequest, decision: PhotoRequestDecision) =>
    toPhotoRequestCall(decision) ? action.run(() => api.decidePhotoRequest(request.id, toPhotoRequestCall(decision)!).then(() => setConfirmingId(null)).then(() => requests.refetch()).then(() => undefined)) : setConfirmingId(decision === 'revoke' ? request.id : null);
  return { direction, setDirection, requests, decide, confirmingId, error: action.error };
}
