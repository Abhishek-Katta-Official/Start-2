import type { EngagementField } from '../types/EngagementField';

export const interestFields: readonly EngagementField[] = [
  { key: 'interestExpiryDays', label: 'Days an interest waits for a reply' },
  { key: 'coolingOffDays', label: 'Cooling-off days after a decline' },
  { key: 'freeDailyInterestLimit', label: 'Interests per day (free members)' },
  { key: 'paidDailyInterestLimit', label: 'Interests per day (paid plans)' },
];

export const shortlistFields: readonly EngagementField[] = [
  { key: 'freeShortlistLimit', label: 'Shortlist size (free members)' },
  { key: 'paidShortlistLimit', label: 'Shortlist size (paid plans)' },
];
