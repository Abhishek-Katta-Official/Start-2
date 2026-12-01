import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import { toQueryString } from '../request/toQueryString';
import type { AccessPermission } from '../types/AccessPermission';
import type { AccessRole } from '../types/AccessRole';
import type { AssignRoleRequest } from '../types/AssignRoleRequest';
import type { EffectivePermissions } from '../types/EffectivePermissions';
import type { PermissionOverrideRequest } from '../types/PermissionOverrideRequest';
import type { SaveRoleRequest } from '../types/SaveRoleRequest';
import type { UserDetails } from '../types/UserDetails';
import type { UserPage } from '../types/UserPage';
import type { UserSearchQuery } from '../types/UserSearchQuery';

const send = (method: string, body?: object) => ({ method, body: body ? JSON.stringify(body) : undefined });
const user = (userId: string, path = '') => apiUrl(`identity/users/${userId}${path}`);

export const identityAdminApi = {
  searchUsers: (query: UserSearchQuery) => requestJson<UserPage>(apiUrl(`identity/users?${toQueryString(query)}`)),
  readUser: (userId: string) => requestJson<UserDetails>(user(userId)),
  applyAction: (userId: string, action: 'suspend' | 'reactivate' | 'unlock' | 'deactivate', reason: string) => requestJson<UserDetails>(user(userId, `/${action}`), send('POST', { reason })),
  revokeSession: (userId: string, sessionId: string) => requestJson<UserDetails>(user(userId, `/sessions/${sessionId}`), send('DELETE')),
  revokeAllSessions: (userId: string) => requestJson<UserDetails>(user(userId, '/sessions'), send('DELETE')),
  assignRole: (userId: string, body: AssignRoleRequest) => requestJson<UserDetails>(user(userId, '/roles'), send('POST', body)),
  revokeRole: (userId: string, assignmentId: string) => requestJson<UserDetails>(user(userId, `/roles/${assignmentId}`), send('DELETE')),
  addOverride: (userId: string, body: PermissionOverrideRequest) => requestJson<UserDetails>(user(userId, '/permissions'), send('POST', body)),
  revokeOverride: (userId: string, overrideId: string) => requestJson<UserDetails>(user(userId, `/permissions/${overrideId}`), send('DELETE')),
  grantTenantAccess: (userId: string, tenantId: string, branchId: string | null, isDefault: boolean) =>
    requestJson<UserDetails>(user(userId, '/tenant-access'), send('POST', { tenantId, branchId, isDefault, expiresOn: null })),
  revokeTenantAccess: (userId: string, accessId: string) => requestJson<UserDetails>(user(userId, `/tenant-access/${accessId}`), send('DELETE')),
  readEffectivePermissions: (userId: string) => requestJson<EffectivePermissions>(user(userId, '/effective-permissions')),
  listRoles: () => requestJson<AccessRole[]>(apiUrl('identity/roles')),
  listPermissions: () => requestJson<AccessPermission[]>(apiUrl('identity/permissions')),
  createRole: (body: SaveRoleRequest) => requestJson<AccessRole>(apiUrl('identity/roles'), send('POST', body)),
  updateRole: (roleId: string, body: SaveRoleRequest) => requestJson<AccessRole>(apiUrl(`identity/roles/${roleId}`), send('PUT', body)),
  setRolePermissions: (roleId: string, permissionCodes: string[]) => requestJson<AccessRole>(apiUrl(`identity/roles/${roleId}/permissions`), send('PUT', { permissionCodes })),
};
