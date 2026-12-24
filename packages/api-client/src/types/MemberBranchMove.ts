export interface MemberBranchMove {
  id: string;
  fromBranchName: string;
  toBranchName: string;
  status: string;
  reason: string;
  requestedOn: string;
  expiresOn: string;
  canRefuse: boolean;
}
