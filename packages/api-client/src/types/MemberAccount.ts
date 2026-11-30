export interface MemberAccount {
  id: string;
  userId: string;
  profileFor: string;
  creationMode: string;
  matchmakingPath: 'NotChosen' | 'SelfService' | 'Assisted';
  branchId: string | null;
  matchmakerId: string | null;
  status: string;
  createdOn: string;
}
