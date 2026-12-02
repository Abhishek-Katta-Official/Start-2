export interface MemberUserLink {
  id: string;
  memberId: string;
  identityUserId: string | null;
  relationshipType: string;
  isPrimary: boolean;
  canManageMembership: boolean;
  canEditProfile: boolean;
  canReceiveNotifications: boolean;
  status: string;
  linkedOn: string | null;
  revokedOn: string | null;
  revocationReason: string | null;
  invitationSentOn: string | null;
  linkReason: string | null;
}
