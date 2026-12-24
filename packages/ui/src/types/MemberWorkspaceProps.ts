export interface MemberWorkspaceProps {
  memberId: string;
  onOpenProfile?: (memberUserId: string) => void;
  onViewCandidate?: (profileId: string) => void;
  onFindBureau?: () => void;
}
