export interface AccountContact {
  id: string;
  contactType: 'Email' | 'Phone';
  value: string;
  isPrimary: boolean;
  isVerified: boolean;
  verifiedOn: string | null;
  isLoginEnabled: boolean;
}
