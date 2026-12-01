import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { UserAccount } from '../types/UserAccount';

export const usersApi = {
  list: () => requestJson<UserAccount[]>(apiUrl('identity')),
  listTenants: () => requestJson<unknown[]>(apiUrl('tenants')),
};
