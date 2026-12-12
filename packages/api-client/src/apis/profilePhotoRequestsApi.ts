import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { PhotoAccessRequest } from '../types/PhotoAccessRequest';
import type { PhotoRequestDirection } from '../types/PhotoRequestDirection';

export const profilePhotoRequestsApi = {
  request: (profileId: string) => requestJson<PhotoAccessRequest>(apiUrl(`profiles/${profileId}/photo-requests`), { method: 'POST' }),
  withdraw: (profileId: string, requestId: string) =>
    requestJson<PhotoAccessRequest>(apiUrl(`profiles/${profileId}/photo-requests/${requestId}/withdraw`), { method: 'POST' }),
  keys: {
    all: ['photo-requests'] as const,
    list: (cacheKey: string, direction: PhotoRequestDirection) => ['photo-requests', cacheKey, direction] as const,
    view: (profileId: string) => ['profile', 'view', profileId] as const,
  },
};
