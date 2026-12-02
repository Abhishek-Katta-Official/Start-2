export interface MemberTenant {
  id: string;
  tenantId: string;
  membershipStatus: string;
  isPrimary: boolean;
  joinedOn: string;
  leftOn: string | null;
  externalMemberReference: string | null;
}
