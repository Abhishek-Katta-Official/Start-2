export interface TenantUser {
  id: string;
  userId: string;
  status: string;
  roleAssignmentReference: string;
  joinedOn: string | null;
  lastAccessOn: string | null;
}
