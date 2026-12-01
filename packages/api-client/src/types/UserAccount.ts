export interface UserAccount {
  id: string;
  phoneNumber: string;
  role: string;
  status: string;
  createdOn: string;
  lastSignInOn: string | null;
}
