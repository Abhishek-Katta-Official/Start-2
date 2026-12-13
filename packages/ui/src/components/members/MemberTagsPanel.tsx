import { useMemberTags } from '../../hooks/useMemberTags';
import { mapTagRows, tagColumns } from '../../mappers/memberRowsMapper';
import type { MemberPanelProps } from '../../types/MemberPanelProps';
import { ActionRow } from '../actions/ActionRow';
import { SelectField } from '../inputs/SelectField';
import { DataTable } from '../display/DataTable';
import { FormCard } from '../layout/FormCard';
import { ChangeError } from './ChangeError';

export function MemberTagsPanel({ details }: MemberPanelProps) {
  const tags = useMemberTags(details.member.id);
  const available = (tags.catalogue.data ?? []).filter((tag) => tag.isActive && !details.tags.includes(tag.code));
  return (
    <>
      <ChangeError error={tags.change.error} />
      <DataTable title="Tags" columns={tagColumns} rows={mapTagRows(tags.assignments.data ?? [], tags.setSelected)} emptyMessage="No tags yet." />
      {tags.selected && <ActionRow actions={[{ label: `Remove ${tags.selected.tagName ?? 'tag'}`, onPress: () => tags.selected && tags.remove(tags.selected), variant: 'secondary' }]} />}
      <FormCard title="Add a tag" subtitle="Tags describe the service, never personal attributes.">
        <SelectField label="Tag" options={available.map((tag) => tag.name)} selected={[]} onChange={(selected) => selected[0] && tags.assign(selected[0])} />
      </FormCard>
    </>
  );
}
