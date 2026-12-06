import { tenantActionRoutes } from '../constants/tenantOptions';
import type { TenantsScreen } from '../types/TenantsScreen';

export const changeTenantStatus = (view: TenantsScreen, action: string) => {
  const details = view.records.details.data;
  const route = tenantActionRoutes[action];
  if (!details || !route) return;
  view.mutations.change.mutate(
    { tenantId: details.id, route, body: { reason: view.reason.trim() || null, expectedVersion: details.version, confirmExportAndRetention: action === 'CompleteClosure' } },
    { onSuccess: () => view.setReason('') },
  );
};
