import { searchOptions } from '../../constants/searchOptions';
import { emptySearchFieldValue } from '../../helpers/emptySearchFieldValue';
import type { CandidateSearchSectionProps } from '../../types/CandidateSearchSectionProps';
import { SelectField } from '../inputs/SelectField';
import { FormCard } from '../layout/FormCard';
import { PremiumButton } from '../actions/PremiumButton';
import { LabeledSwitch } from '../inputs/LabeledSwitch';
import { SearchFieldEditor } from './SearchFieldEditor';

export function SearchFilterForm({ search }: CandidateSearchSectionProps) {
  const { form } = search;
  return (
    <FormCard title="Filters" subtitle="Values inside one filter widen the search; different filters narrow it.">
      <SelectField label="Search with" options={searchOptions.modes} selected={form.values.mode} onChange={form.bind('mode')} isRequired />
      <SelectField label="Sort by" options={searchOptions.sorts} selected={form.values.sort} onChange={form.bind('sort')} isRequired />
      <SelectField label="Profiles you've already contacted" options={searchOptions.contacted} selected={form.values.contacted} onChange={form.bind('contacted')} />
      <LabeledSwitch label="Include profiles that have not filled a filtered field" value={form.values.includeUnknown} onChange={form.bind('includeUnknown')} />
      {form.values.mode[0] !== 'Preference' &&
        search.fields.map((field) => (
          <SearchFieldEditor key={field.code} field={field} value={form.values.fields[field.code] ?? emptySearchFieldValue} onChange={search.changeField(field.code)} />
        ))}
      <PremiumButton label={search.execution.action.isBusy ? 'Searching…' : 'Search'} onPress={search.search} />
    </FormCard>
  );
}
