export interface MemberListItem {
  id: string;
  publicId: string;
  userId: string;
  memberNumber: string;
  memberType: string;
  status: string;
  registrationChannel: string | null;
  sourceCode: string | null;
  tenantId: string | null;
  branchId: string | null;
  registeredOn: string;
  primaryManagerUserId: string | null;
  isTestRecord: boolean;
}
