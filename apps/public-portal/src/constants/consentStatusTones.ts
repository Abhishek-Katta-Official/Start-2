import type { ConsentRecordStatus } from '@matrimony/api-client';
import type { BadgeTone } from '@matrimony/ui';

export const consentStatusTones: Record<ConsentRecordStatus, BadgeTone> = {
  Granted: 'verified',
  Denied: 'pending',
  Withdrawn: 'rejected',
  Expired: 'rejected',
};
