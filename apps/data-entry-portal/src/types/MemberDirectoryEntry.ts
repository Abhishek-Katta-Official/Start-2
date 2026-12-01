export interface MemberDirectoryEntry {
  userId: string;
  accountId: string;
  code: string;
  name: string;
  completion: number;
  profileStatus: string | null;
  accountStatus: string;
  displayStatus: string;
  matchmakerId: string | null;
  matchmakerName: string;
  branchName: string | null;
}
