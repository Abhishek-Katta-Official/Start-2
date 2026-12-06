import { ActionRow, FormCard, Notice, StatusPill, TextField, humanize } from '@matrimony/ui';
import { changeTenantStatus } from '../../helpers/changeTenantStatus';
import { mapLifecycleActions, mapTenantFacts } from '../../mappers/tenantMapper';
import type { TenantPanelProps } from '../../types/TenantPanelProps';

export function TenantDetailPanel({ view }: TenantPanelProps) {
  const details = view.records.details.data;
  return !details ? (
    <FormCard title="Selected bureau" subtitle="Choose a bureau in the list to see its details and change its status." />
  ) : (
    <FormCard title={details.displayName} subtitle="Suspension keeps every record and stops staff sign-in. Give a reason for every change except activation.">
      <StatusPill label={humanize(details.status)} />
      <Notice tone="info" title="Details" items={mapTenantFacts(details)} />
      {details.missingReadinessChecks.length > 0 && <Notice tone="warning" title="Not ready to activate" items={details.missingReadinessChecks.map(humanize)} />}
      <TextField label="Reason" value={view.reason} onChangeText={view.setReason} multiline maxLength={500} />
      <ActionRow actions={mapLifecycleActions(details, (action) => changeTenantStatus(view, action))} />
      {details.provisioning?.status === 'Failed' && <ActionRow actions={[{ label: 'Retry provisioning', onPress: () => view.mutations.resume.mutate(details.id) }]} />}
    </FormCard>
  );
}
