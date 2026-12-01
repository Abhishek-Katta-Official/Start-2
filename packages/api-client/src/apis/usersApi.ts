import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { UserAccount } from '../types/UserAccount';

const put = (body: object) => ({ method: 'PUT', body: JSON.stringify(body) });

export const usersApi = {
  list: () => requestJson<UserAccount[]>(apiUrl('identity')),
  changeRole: (userId: string, role: string) => requestJson<UserAccount>(apiUrl(`identity/users/${userId}/role`), put({ role })),
  changeStatus: (userId: string, status: string) => requestJson<UserAccount>(apiUrl(`identity/users/${userId}/status`), put({ status })),
  listTenants: () => requestJson<unknown[]>(apiUrl('tenants')),
};
