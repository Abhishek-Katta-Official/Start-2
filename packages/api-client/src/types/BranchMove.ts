export interface BranchMove {
  id: string;
  memberUserId: string;
  memberName: string;
  fromBranchId: string;
  fromBranchName: string;
  toBranchId: string;
  toBranchName: string;
  status: string;
  reason: string;
  requestedByName: string | null;
  requestedOn: string;
  expiresOn: string;
  decidedByName: string | null;
  decidedOn: string | null;
  decisionNote: string | null;
  availableActions: string[];
}
