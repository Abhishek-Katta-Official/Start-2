import type { TenantLifecycleRoute } from '@matrimony/api-client';

export const tenantStatusTabs = ['All', 'Provisioning', 'Active', 'Suspended', 'Closing'] as const;

export const tenantTypes = ['Bureau', 'Franchise', 'Agency', 'Enterprise', 'Internal'] as const;

export const tenantActionRoutes: Record<string, TenantLifecycleRoute> = {
  Activate: 'activate',
  Suspend: 'suspend',
  Reactivate: 'reactivate',
  RequestClosure: 'close',
  CompleteClosure: 'closure/complete',
};

export const tenantActionLabels: Record<string, string> = {
  Activate: 'Activate',
  Suspend: 'Suspend',
  Reactivate: 'Reactivate',
  RequestClosure: 'Start closure',
  CompleteClosure: 'Complete closure (export and retention done)',
};
