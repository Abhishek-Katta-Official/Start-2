import type { Branch, Tenant } from '@matrimony/api-client';

export interface BureauNames {
  branches: readonly Branch[];
  tenants: readonly Tenant[];
  branchName: (branchId: string | null | undefined) => string;
  tenantName: (tenantId: string | null | undefined) => string;
}
