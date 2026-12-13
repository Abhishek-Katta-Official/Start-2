import { callApi } from './callApi';
import { DemoApiError } from './DemoApiError';
import type { demoBrokers } from './demoPeople';
import { ignoreWhen } from './ignoreWhen';

interface RegisteredUser {
  user: { id: string };
  isExisting: boolean;
}

interface UserSearchPage {
  items: { id: string; phoneNumber: string }[];
}

async function findExistingStaff(adminToken: string, phoneNumber: string): Promise<RegisteredUser> {
  const page = await callApi<UserSearchPage>(`identity/users?text=${phoneNumber}`, { token: adminToken });
  const user = page.items.find((item) => item.phoneNumber.endsWith(phoneNumber));
  if (!user) throw new Error(`Staff account ${phoneNumber} exists but the user search did not return it.`);
  return { user: { id: user.id }, isExisting: true };
}

async function registerOrFind(adminToken: string, broker: (typeof demoBrokers)[number]) {
  const register = callApi<RegisteredUser>('identity/users', { method: 'POST', token: adminToken, body: { phoneNumber: broker.phoneNumber, displayName: broker.displayName } });
  return register.catch((error: unknown) => {
    if (error instanceof DemoApiError && error.code === 'identity.walk_in_unavailable') return findExistingStaff(adminToken, broker.phoneNumber);
    throw error;
  });
}

export async function seedBroker(adminToken: string, broker: (typeof demoBrokers)[number]) {
  const registered = await registerOrFind(adminToken, broker);
  const scope = { tenantId: broker.tenantId, branchId: broker.branchId };
  await callApi(`identity/users/${registered.user.id}/roles`, { method: 'POST', token: adminToken, body: { roleCode: broker.roleCode, ...scope, expiresOn: null } }).catch(ignoreWhen([400, 409]));
  await callApi(`identity/users/${registered.user.id}/tenant-access`, { method: 'POST', token: adminToken, body: { ...scope, isDefault: true, expiresOn: null } }).catch(ignoreWhen([400, 409]));
  return `${broker.displayName} (${broker.roleCode}, ${broker.phoneNumber}) ${registered.isExisting ? 'already exists, access checked' : 'created'}`;
}
