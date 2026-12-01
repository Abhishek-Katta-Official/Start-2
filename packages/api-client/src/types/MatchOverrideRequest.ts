export interface MatchOverrideRequest {
  memberUserId: string;
  candidateUserId: string;
  kind: 'Include' | 'Exclude';
  note: string;
}
