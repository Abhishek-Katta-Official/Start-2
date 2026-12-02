export interface LinkUserRequest {
  identityUserId?: string | null;
  relationshipType: string;
  isPrimary: boolean;
  canManageMembership: boolean;
  canEditProfile: boolean;
  canReceiveNotifications: boolean;
  reason?: string | null;
}
