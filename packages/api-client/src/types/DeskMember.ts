export interface DeskMember {
  memberUserId: string;
  displayName: string;
  matchmakerId: string;
  matchmakerName: string;
  assignedOn: string;
  allowedActions: string[];
  permissionExpiresOn: string | null;
  openProposalCount: number;
  changeRequestedOn: string | null;
  changeRequestReason: string | null;
}
