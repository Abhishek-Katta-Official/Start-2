export interface MatchmakerAssignment {
  id: string;
  matchmakerId: string;
  displayName: string;
  languages: string;
  yearsOfExperience: number;
  assignedOn: string;
  endedOn: string | null;
  endReason: string | null;
  changeRequestedOn: string | null;
}
