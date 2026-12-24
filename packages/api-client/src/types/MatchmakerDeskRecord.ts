export interface MatchmakerDeskRecord {
  id: string;
  branchId: string;
  userId: string;
  displayName: string;
  languages: string;
  yearsOfExperience: number;
  status: string;
  activeCount: number;
  capacityLimit: number;
  revision: number;
  availableActions: string[];
}
