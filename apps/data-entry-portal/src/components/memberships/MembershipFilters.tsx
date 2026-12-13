import { SelectField, FormCard, FormSection, TextField } from '@matrimony/ui';
import { membershipSorts, membershipStatuses, membershipTypes } from '../../mappers/membershipSearchMapper';
import type { MembershipFiltersProps } from '../../types/MembershipFiltersProps';

export function MembershipFilters({ search }: MembershipFiltersProps) {
  const { form, names, tags } = search;
  const choose = (field: 'status' | 'memberType' | 'branch' | 'tag' | 'sortBy') => (selected: string[]) => { form.bind(field)(selected[0] ?? 'Any'); search.setPage(1); };
  return (
    <FormCard title="Find memberships" subtitle="Filters, sorting and paging run on the server and only show members of your bureau and branches.">
      <TextField label="Member number, public ID or bureau reference" value={form.values.text} onChangeText={form.bind('text')} placeholder="HYD-MBR-000001" />
      <FormSection title="Filters">
        <SelectField label="Status" options={membershipStatuses} selected={[form.values.status]} onChange={choose('status')} />
        <SelectField label="Member type" options={membershipTypes} selected={[form.values.memberType]} onChange={choose('memberType')} />
        <SelectField label="Branch" options={['Any', ...names.branches.map((branch) => branch.name)]} selected={[form.values.branch]} onChange={choose('branch')} />
        <SelectField label="Tag" options={['Any', ...(tags.data ?? []).map((tag) => tag.name)]} selected={[form.values.tag]} onChange={choose('tag')} />
        <SelectField label="Sort" options={membershipSorts} selected={[form.values.sortBy]} onChange={choose('sortBy')} />
      </FormSection>
    </FormCard>
  );
}
