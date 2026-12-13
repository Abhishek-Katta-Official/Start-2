import { useMemberRelationships } from '../../hooks/useMemberRelationships';
import { mapRelationshipRows, relationshipColumns } from '../../mappers/memberRowsMapper';
import { can } from '../../mappers/memberWorkspaceMapper';
import type { MemberPanelProps } from '../../types/MemberPanelProps';
import { ActionRow } from '../actions/ActionRow';
import { SelectField } from '../inputs/SelectField';
import { DataTable } from '../display/DataTable';
import { FormCard } from '../layout/FormCard';
import { FormSection } from '../layout/FormSection';
import { TextField } from '../inputs/TextField';
import { ChangeError } from './ChangeError';

const relationshipTypes = ['Parent', 'Child', 'Sibling', 'Spouse', 'Guardian', 'Other'];

export function MemberRelationshipsPanel({ details }: MemberPanelProps) {
  const relationships = useMemberRelationships(details.member.id);
  const selected = relationships.selected;
  return (
    <>
      <ChangeError error={relationships.change.error} />
      <DataTable title="Related members" columns={relationshipColumns} rows={mapRelationshipRows(relationships.relationships.data ?? [], relationships.setSelected)} emptyMessage="No related members. Family details belong in the profile." />
      {selected && can(details, 'ManageRelationships') && <ActionRow actions={[
        { label: 'Confirm', onPress: () => relationships.decide(selected, 'Confirmed') },
        { label: 'Reject', onPress: () => relationships.decide(selected, 'Rejected'), variant: 'secondary' },
        { label: 'End', onPress: () => relationships.decide(selected, 'Ended'), variant: 'ghost' },
      ]} />}
      {can(details, 'ManageRelationships') && (
        <FormCard title="Relate to another member" subtitle="Use this only when both people have their own membership. It never grants account access.">
          <FormSection title="Relationship">
            <TextField label="Related member number" value={relationships.form.values.target} onChangeText={relationships.form.bind('target')} placeholder="MBR-000125" isRequired />
            <SelectField label="This member is the related member's" options={relationshipTypes} selected={[relationships.form.values.kind]} onChange={(chosen) => relationships.form.bind('kind')(chosen[0] ?? 'Other')} isRequired />
          </FormSection>
          <ActionRow actions={[{ label: 'Add relationship', onPress: relationships.relate }]} />
        </FormCard>
      )}
    </>
  );
}
