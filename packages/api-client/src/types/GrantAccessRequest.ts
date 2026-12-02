export interface GrantAccessRequest {
  identityUserId: string;
  accessScope: string;
  expiresOn?: string | null;
  reason?: string | null;
}
