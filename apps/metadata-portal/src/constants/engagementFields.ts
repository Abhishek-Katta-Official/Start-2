import type { EngagementField } from '../types/EngagementField';

export const interestFields: readonly EngagementField[] = [
  { key: 'interestExpiryDays', label: 'Days an interest waits for a reply' },
  { key: 'coolingOffDays', label: 'Cooling-off days after a decline' },
  { key: 'freeDailyInterestLimit', label: 'Interests per day (free members)' },
  { key: 'paidDailyInterestLimit', label: 'Interests per day (paid plans)' },
  { key: 'replyNudgeThreshold', label: 'Overdue replies that pause sending (0 = off)' },
  { key: 'replyNudgeAfterDays', label: 'Days before a received interest is overdue' },
];

export const shortlistFields: readonly EngagementField[] = [
  { key: 'freeShortlistLimit', label: 'Shortlist size (free members)' },
  { key: 'paidShortlistLimit', label: 'Shortlist size (paid plans)' },
  { key: 'maxShortlists', label: 'Shortlists per member' },
  { key: 'maxNotesPerCandidate', label: 'Notes per candidate' },
  { key: 'noteMaxLength', label: 'Characters per note' },
  { key: 'maxTagsPerMember', label: 'Custom tags per member' },
  { key: 'maxTagsPerCandidate', label: 'Tags per candidate' },
  { key: 'maxCandidatesForComparison', label: 'Profiles in one comparison' },
  { key: 'maxRemindersPerCandidate', label: 'Open reminders per candidate' },
];
