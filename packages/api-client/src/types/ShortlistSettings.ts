export interface ShortlistSettings {
  freeLimit: number;
  paidLimit: number;
  maxShortlists?: number;
  allowNotes?: boolean;
  maxNotesPerCandidate?: number;
  noteMaxLength?: number;
  allowCustomTags?: boolean;
  maxTagsPerMember?: number;
  maxTagsPerCandidate?: number;
  allowComparison?: boolean;
  maxCandidatesForComparison?: number;
  allowReminders?: boolean;
  maxRemindersPerCandidate?: number;
}
