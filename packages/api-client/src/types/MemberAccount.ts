export interface MemberAccount {
  id: string;
  userId: string;
  publicId: string;
  memberNumber: string;
  memberType: string;
  profileFor: string;
  creationMode: string;
  matchmakingPath: 'NotChosen' | 'SelfService' | 'Assisted';
  branchId: string | null;
  matchmakerId: string | null;
  status: string;
  registeredOn: string;
  activatedOn: string | null;
  suspendedOn: string | null;
  closedOn: string | null;
  closureReasonCode: string | null;
  isTestRecord: boolean;
  mergedIntoMemberId: string | null;
  createdOn: string;
}
