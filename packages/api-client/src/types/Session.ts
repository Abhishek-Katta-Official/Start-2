import type { CurrentUser } from './CurrentUser';

export interface Session {
  accessToken: string;
  expiresOn: string;
  user: CurrentUser;
  isNewUser: boolean;
}
