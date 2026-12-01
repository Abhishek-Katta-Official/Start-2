export interface OverrideDraft {
  kind: 'Include' | 'Exclude';
  candidateUserId: string;
  candidateName: string;
}
