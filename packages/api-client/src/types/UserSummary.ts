export interface UserSummary {
  id: string;
  publicId: string;
  displayName: string | null;
  email: string | null;
  phoneNumber: string | null;
  role: string;
  status: string;
  isEmailVerified: boolean;
  isPhoneVerified: boolean;
  isMfaEnabled: boolean;
  lastSignInOn: string | null;
  createdOn: string;
}
