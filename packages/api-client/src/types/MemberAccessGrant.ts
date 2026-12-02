export interface MemberAccessGrant {
  id: string;
  memberId: string;
  identityUserId: string;
  accessScope: string;
  grantedOn: string;
  expiresOn: string | null;
  revokedOn: string | null;
  grantedByUserId: string;
  revokedByUserId: string | null;
  reason: string | null;
  isEffective: boolean;
}
