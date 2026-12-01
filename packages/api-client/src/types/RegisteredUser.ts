import type { UserAccount } from './UserAccount';

export interface RegisteredUser {
  user: UserAccount;
  isExisting: boolean;
}
