import type { PhotoAccessRequestStatus } from './PhotoAccessRequestStatus';
import type { PhotoRequestCounterpart } from './PhotoRequestCounterpart';
import type { PhotoRequestDirection } from './PhotoRequestDirection';

export interface PhotoAccessRequest {
  id: string;
  profileId: string;
  ownerUserId: string;
  requesterUserId: string;
  direction: PhotoRequestDirection;
  status: PhotoAccessRequestStatus;
  requestedOn: string;
  decidedOn: string | null;
  nextRequestAllowedOn: string | null;
  counterpart: PhotoRequestCounterpart | null;
}
