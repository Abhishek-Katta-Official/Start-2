import { useMemberConsents } from '../../hooks/useMemberConsents';
import { consentColumns, mapConsentRows } from '../../mappers/memberRowsMapper';
import { can } from '../../mappers/memberWorkspaceMapper';
import type { MemberPanelProps } from '../../types/MemberPanelProps';
import { ActionRow } from '../actions/ActionRow';
import { DataTable } from '../display/DataTable';
import { FormCard } from '../layout/FormCard';
import { ChangeError } from './ChangeError';

const managed = ['Terms', 'Privacy', 'Marketing', 'ServiceCommunication', 'DataProcessing'];

export function MemberConsentsPanel({ details }: MemberPanelProps) {
  const consents = useMemberConsents(details.member.id);
  return (
    <>
      <ChangeError error={consents.change.error} />
      {can(details, 'ManageConsents') && (
        <FormCard title="Consent choices" subtitle="Marketing is optional and never needed for the service. Every change adds a new record; earlier evidence is kept.">
          <ActionRow actions={managed.map((type) => consents.latest(type)?.isGranted
            ? { label: `Withdraw ${type === 'ServiceCommunication' ? 'service messages' : type.toLowerCase()}`, onPress: () => consents.record(type, false), variant: 'secondary' as const }
            : { label: `Give ${type === 'ServiceCommunication' ? 'service messages' : type.toLowerCase()} consent`, onPress: () => consents.record(type, true) })} />
        </FormCard>
      )}
      <DataTable title="Consent history" columns={consentColumns} rows={mapConsentRows(consents.consents.data ?? [])} emptyMessage="No consent recorded yet." />
    </>
  );
}
