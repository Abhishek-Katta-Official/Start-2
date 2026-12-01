export interface MatchOverride {
  id: string;
  memberUserId: string;
  candidateUserId: string;
  candidateDisplayName: string;
  kind: 'Include' | 'Exclude';
  note: string;
  matchmakerUserId: string;
  createdOn: string;
}
