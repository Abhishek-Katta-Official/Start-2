import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { tenantKeys, tenantsApi } from '@matrimony/api-client';
import { tenantStatusTabs } from '../constants/tenantOptions';
import { useInvitationMutations } from './useInvitationMutations';
import { useTenantMutations } from './useTenantMutations';
import { useTenantRecords } from './useTenantRecords';

export function useTenantsScreen() {
  const tenants = useQuery({ queryKey: tenantKeys.list(null), queryFn: () => tenantsApi.listAll(null) });
  const [tab, setTab] = useState<string>(tenantStatusTabs[0]);
  const [selectedId, select] = useState<string | null>(null);
  const [reason, setReason] = useState('');
  const records = useTenantRecords(selectedId);
  return { tenants, tab, setTab, selectedId, select, reason, setReason, records, mutations: useTenantMutations(), invitations: useInvitationMutations(selectedId) };
}
