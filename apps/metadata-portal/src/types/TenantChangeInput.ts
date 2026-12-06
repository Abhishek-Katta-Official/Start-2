import type { TenantLifecycleRequest, TenantLifecycleRoute } from '@matrimony/api-client';

export interface TenantChangeInput {
  tenantId: string;
  route: TenantLifecycleRoute;
  body: TenantLifecycleRequest;
}
