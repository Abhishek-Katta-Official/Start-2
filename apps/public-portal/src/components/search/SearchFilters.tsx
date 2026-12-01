import { ChoiceChips, FormCard, PremiumButton, TextField } from '@matrimony/ui';
import { profileOptions } from '../../constants/profileOptions';
import type { SearchFiltersProps } from '../../types/SearchFiltersProps';
import { FieldRow } from '../FieldRow';

export function SearchFilters({ form, onSearch }: SearchFiltersProps) {
  return (
    <FormCard title="Filters" subtitle="Education and mother tongue need the Basic plan or higher.">
      <ChoiceChips label="Looking for" options={profileOptions.genders} selected={form.values.gender} onChange={form.bind('gender')} />
      <FieldRow>
        <TextField label="Minimum age" value={form.values.minAge} onChangeText={form.bind('minAge')} keyboardType="number-pad" maxLength={2} />
        <TextField label="Maximum age" value={form.values.maxAge} onChangeText={form.bind('maxAge')} keyboardType="number-pad" maxLength={2} />
      </FieldRow>
      <ChoiceChips label="City" options={profileOptions.cities} selected={form.values.cities} onChange={form.bind('cities')} allowsMultiple />
      <ChoiceChips label="Religion" options={profileOptions.religions} selected={form.values.religions} onChange={form.bind('religions')} allowsMultiple />
      <ChoiceChips label="Education (Basic plan+)" options={profileOptions.educations} selected={form.values.educations} onChange={form.bind('educations')} allowsMultiple />
      <ChoiceChips label="Mother tongue (Basic plan+)" options={profileOptions.motherTongues} selected={form.values.motherTongues} onChange={form.bind('motherTongues')} allowsMultiple />
      <PremiumButton label="Search" onPress={onSearch} />
    </FormCard>
  );
}
