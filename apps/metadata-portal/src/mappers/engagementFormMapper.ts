import type { EngagementSettings, ShortlistSettings } from '@matrimony/api-client';
import { toWholeNumber } from '../helpers/toWholeNumber';
import type { EngagementFormValues } from '../types/forms/EngagementFormValues';

export const mapEngagementForm = (interest: EngagementSettings, shortlist: ShortlistSettings): EngagementFormValues => ({
  interestExpiryDays: `${interest.interestExpiryDays}`,
  coolingOffDays: `${interest.coolingOffDays}`,
  freeDailyInterestLimit: `${interest.freeDailyInterestLimit}`,
  paidDailyInterestLimit: `${interest.paidDailyInterestLimit}`,
  replyNudgeThreshold: `${interest.replyNudgeThreshold ?? 10}`,
  replyNudgeAfterDays: `${interest.replyNudgeAfterDays ?? 3}`,
  freeShortlistLimit: `${shortlist.freeLimit}`,
  paidShortlistLimit: `${shortlist.paidLimit}`,
  maxShortlists: `${shortlist.maxShortlists ?? 10}`,
  maxNotesPerCandidate: `${shortlist.maxNotesPerCandidate ?? 20}`,
  noteMaxLength: `${shortlist.noteMaxLength ?? 1000}`,
  maxTagsPerMember: `${shortlist.maxTagsPerMember ?? 30}`,
  maxTagsPerCandidate: `${shortlist.maxTagsPerCandidate ?? 10}`,
  maxCandidatesForComparison: `${shortlist.maxCandidatesForComparison ?? 4}`,
  maxRemindersPerCandidate: `${shortlist.maxRemindersPerCandidate ?? 5}`,
  allowNotes: shortlist.allowNotes ?? true,
  allowCustomTags: shortlist.allowCustomTags ?? true,
  allowComparison: shortlist.allowComparison ?? true,
  allowReminders: shortlist.allowReminders ?? true,
});

export const mapInterestSettingsRequest = (values: EngagementFormValues): EngagementSettings => ({
  interestExpiryDays: toWholeNumber(values.interestExpiryDays),
  coolingOffDays: toWholeNumber(values.coolingOffDays),
  freeDailyInterestLimit: toWholeNumber(values.freeDailyInterestLimit),
  paidDailyInterestLimit: toWholeNumber(values.paidDailyInterestLimit),
  replyNudgeThreshold: toWholeNumber(values.replyNudgeThreshold),
  replyNudgeAfterDays: toWholeNumber(values.replyNudgeAfterDays),
});

export const mapShortlistSettingsRequest = (values: EngagementFormValues): ShortlistSettings => ({
  freeLimit: toWholeNumber(values.freeShortlistLimit),
  paidLimit: toWholeNumber(values.paidShortlistLimit),
  maxShortlists: toWholeNumber(values.maxShortlists),
  allowNotes: values.allowNotes,
  maxNotesPerCandidate: toWholeNumber(values.maxNotesPerCandidate),
  noteMaxLength: toWholeNumber(values.noteMaxLength),
  allowCustomTags: values.allowCustomTags,
  maxTagsPerMember: toWholeNumber(values.maxTagsPerMember),
  maxTagsPerCandidate: toWholeNumber(values.maxTagsPerCandidate),
  allowComparison: values.allowComparison,
  maxCandidatesForComparison: toWholeNumber(values.maxCandidatesForComparison),
  allowReminders: values.allowReminders,
  maxRemindersPerCandidate: toWholeNumber(values.maxRemindersPerCandidate),
});
