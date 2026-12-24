import type { Branch, Tenant } from '@matrimony/api-client';
import type { BureauNames } from '../types/BureauNames';

export const mapBureauNames = (branches: readonly Branch[], tenants: readonly Tenant[]): BureauNames => ({
  branches,
  tenants,
  branchName: (branchId) => (branchId ? branches.find((branch) => branch.id === branchId)?.name ?? 'A branch that is not open now' : '—'),
  tenantName: (tenantId) => (tenantId ? tenants.find((tenant) => tenant.id === tenantId)?.name ?? 'Unknown bureau' : 'No bureau'),
});
