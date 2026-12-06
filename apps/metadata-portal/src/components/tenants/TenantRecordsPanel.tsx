import { DataTable } from '@matrimony/ui';
import { mapAuditRows, mapHistoryRows } from '../../mappers/tenantMapper';
import type { TenantPanelProps } from '../../types/TenantPanelProps';
import { TenantInvitationsCard } from './TenantInvitationsCard';

export function TenantRecordsPanel({ view }: TenantPanelProps) {
  return (
    <>
      <TenantInvitationsCard view={view} />
      <DataTable title="Status history" columns={['Date', 'Action', 'Status', 'Reason']} rows={mapHistoryRows(view.records.history.data)} emptyMessage="No status changes yet." />
      <DataTable title="Audit" columns={['Date', 'Action', 'Change', 'Reason']} rows={mapAuditRows(view.records.audit.data)} emptyMessage="No audit entries yet." />
    </>
  );
}
