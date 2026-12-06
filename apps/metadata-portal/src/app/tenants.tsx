import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { DataTable, InfoCard, Notice, ResponsiveGrid, ScreenContainer, SegmentedTabs, describeError } from '@matrimony/ui';
import { RequirePlatformAdmin } from '../components/RequirePlatformAdmin';
import { NewTenantCard } from '../components/tenants/NewTenantCard';
import { TenantDetailPanel } from '../components/tenants/TenantDetailPanel';
import { TenantRecordsPanel } from '../components/tenants/TenantRecordsPanel';
import { tenantStatusTabs } from '../constants/tenantOptions';
import { useTenantsScreen } from '../hooks/useTenantsScreen';
import { filterTenants, mapTenantCards, mapTenantRows } from '../mappers/tenantMapper';

function Tenants() {
  const view = useTenantsScreen();
  return (
    <ScreenContainer overline="Metadata Portal" title="Bureaus (tenants)" subtitle="Create and provision bureaus, check readiness, activate, suspend, reactivate and close them. Every change is recorded." aside={<><TenantDetailPanel view={view} /><NewTenantCard view={view} /></>}>
      <SegmentedTabs tabs={tenantStatusTabs} active={view.tab} onChange={view.setTab} />
      {view.mutations.error && <Notice tone="danger" title={describeError(view.mutations.error) ?? ''} />}
      <ResponsiveGrid>
        {mapTenantCards(view.tenants.data).map((card) => <InfoCard key={card.title} {...card} />)}
      </ResponsiveGrid>
      {view.tenants.isPending ? (
        <ActivityIndicator color={colors.primary} />
      ) : (
        <DataTable title="Bureaus" columns={['Bureau', 'Code', 'Type', 'Created', 'Status']} rows={mapTenantRows(filterTenants(view.tenants.data, view.tab), view.select)} emptyMessage="No bureaus in this view." hasStatusColumn />
      )}
      {view.selectedId && <TenantRecordsPanel view={view} />}
    </ScreenContainer>
  );
}

export default function TenantsScreen() {
  return (
    <RequirePlatformAdmin>
      <Tenants />
    </RequirePlatformAdmin>
  );
}
