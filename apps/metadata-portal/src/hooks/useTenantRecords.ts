import { useQuery } from '@tanstack/react-query';
import { tenantKeys, tenantsApi } from '@matrimony/api-client';

export function useTenantRecords(tenantId: string | null) {
  const enabled = tenantId !== null;
  const details = useQuery({ queryKey: tenantKeys.details(tenantId ?? ''), queryFn: () => tenantsApi.readDetails(tenantId ?? ''), enabled });
  const history = useQuery({ queryKey: tenantKeys.records(tenantId ?? '', 'history'), queryFn: () => tenantsApi.listHistory(tenantId ?? ''), enabled });
  const invitations = useQuery({ queryKey: tenantKeys.records(tenantId ?? '', 'invitations'), queryFn: () => tenantsApi.listInvitations(tenantId ?? ''), enabled });
  const audit = useQuery({ queryKey: tenantKeys.records(tenantId ?? '', 'audit'), queryFn: () => tenantsApi.listAudit(tenantId ?? ''), enabled });
  return { details, history, invitations, audit };
}
