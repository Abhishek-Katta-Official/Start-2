export interface MemberBlock {
  blockedUserId: string;
  blockedDisplayName: string;
  reasonCode: string | null;
  reason: string | null;
  blockedOn: string;
}
