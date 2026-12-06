export interface TenantInvitation {
  id: string;
  tenantId: string;
  email: string;
  roleCode: string;
  status: string;
  expiresOn: string;
  sentCount: number;
  lastSentOn: string;
  invitedByUserId: string | null;
  acceptedByUserId: string | null;
  acceptedOn: string | null;
}
