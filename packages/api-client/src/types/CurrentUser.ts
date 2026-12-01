export interface CurrentUser {
  userId: string;
  phoneNumber: string | null;
  role: string;
  isStaff: boolean;
  displayName: string | null;
  email: string | null;
  accountStatus: string;
  isEmailVerified: boolean;
  isPhoneVerified: boolean;
  hasPassword: boolean;
}
