import { callApi } from './callApi';
import type { demoBrokers } from './demoPeople';
import { ignoreWhen } from './ignoreWhen';

interface RegisteredUser {
  user: { id: string };
  isExisting: boolean;
}

export async function seedBroker(adminToken: string, broker: (typeof demoBrokers)[number]) {
  const registered = await callApi<RegisteredUser>('identity/users', { method: 'POST', token: adminToken, body: { phoneNumber: broker.phoneNumber, displayName: broker.displayName } });
  const scope = { tenantId: broker.tenantId, branchId: broker.branchId };
  await callApi(`identity/users/${registered.user.id}/roles`, { method: 'POST', token: adminToken, body: { roleCode: broker.roleCode, ...scope, expiresOn: null } }).catch(ignoreWhen([400, 409]));
  await callApi(`identity/users/${registered.user.id}/tenant-access`, { method: 'POST', token: adminToken, body: { ...scope, isDefault: true, expiresOn: null } }).catch(ignoreWhen([400, 409]));
  return `${broker.displayName} (${broker.roleCode}, ${broker.phoneNumber}) ${registered.isExisting ? 'already exists, access checked' : 'created'}`;
}
