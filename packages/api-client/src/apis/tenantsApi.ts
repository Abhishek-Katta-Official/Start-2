import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import { toQueryString } from '../request/toQueryString';
import type { CreateTenantRequest } from '../types/CreateTenantRequest';
import type { Tenant } from '../types/Tenant';
import type { TenantAuditEntry } from '../types/TenantAuditEntry';
import type { TenantDetails } from '../types/TenantDetails';
import type { TenantInvitation } from '../types/TenantInvitation';
import type { TenantLifecycleRequest } from '../types/TenantLifecycleRequest';
import type { TenantLifecycleRoute } from '../types/TenantLifecycleRoute';
import type { TenantProvisioning } from '../types/TenantProvisioning';
import type { TenantStatusChange } from '../types/TenantStatusChange';
import type { TenantUser } from '../types/TenantUser';

const post = (body?: object) => ({ method: 'POST', body: body ? JSON.stringify(body) : undefined });
const tenant = (tenantId: string, path = '') => apiUrl(`tenants/${tenantId}${path}`);

export const tenantsApi = {
  listActive: () => requestJson<Tenant[]>(apiUrl('tenants')),
  listAll: (status?: string | null) => requestJson<Tenant[]>(apiUrl(`tenants/manage?${toQueryString({ status })}`)),
  readCurrent: () => requestJson<TenantDetails>(apiUrl('tenants/current')),
  readDetails: (tenantId: string) => requestJson<TenantDetails>(tenant(tenantId, '/details')),
  create: (body: CreateTenantRequest) => requestJson<TenantDetails>(apiUrl('tenants'), post(body)),
  resumeProvisioning: (tenantId: string) => requestJson<TenantDetails>(tenant(tenantId, '/provisioning/resume'), post()),
  readProvisioning: (tenantId: string) => requestJson<TenantProvisioning>(tenant(tenantId, '/provisioning')),
  changeStatus: (tenantId: string, route: TenantLifecycleRoute, body: TenantLifecycleRequest) => requestJson<TenantDetails>(tenant(tenantId, `/${route}`), post(body)),
  listHistory: (tenantId: string) => requestJson<TenantStatusChange[]>(tenant(tenantId, '/history')),
  listAudit: (tenantId: string) => requestJson<TenantAuditEntry[]>(tenant(tenantId, '/audit')),
  listUsers: (tenantId: string) => requestJson<TenantUser[]>(tenant(tenantId, '/users')),
  listInvitations: (tenantId: string) => requestJson<TenantInvitation[]>(tenant(tenantId, '/invitations')),
  invite: (tenantId: string, email: string) => requestJson<TenantInvitation>(tenant(tenantId, '/invitations'), post({ email })),
  resendInvitation: (tenantId: string, invitationId: string) => requestJson<TenantInvitation>(tenant(tenantId, `/invitations/${invitationId}/resend`), post()),
  revokeInvitation: (tenantId: string, invitationId: string) => requestJson<TenantInvitation>(tenant(tenantId, `/invitations/${invitationId}/revoke`), post()),
  acceptInvitation: (token: string) => requestJson<TenantInvitation>(apiUrl('tenants/invitations/accept'), post({ token })),
};
