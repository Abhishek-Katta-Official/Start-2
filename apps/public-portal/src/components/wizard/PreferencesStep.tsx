import { ChoiceChips, FormCard, TextField, describeError, useFormState } from '@matrimony/ui';
import { profileOptions } from '../../constants/profileOptions';
import { useMyPreferences } from '../../hooks/useMyPreferences';
import { useSavePreferences } from '../../hooks/useSavePreferences';
import { mapPreferencesForm, mapPreferencesRequest } from '../../mappers/preferencesFormMapper';
import type { WizardStepProps } from '../../types/WizardStepProps';
import { FieldRow } from '../FieldRow';
import { StepFooter } from '../StepFooter';

export function PreferencesStep({ onSaved }: WizardStepProps) {
  const form = useFormState(mapPreferencesForm(useMyPreferences().data));
  const saver = useSavePreferences();
  return (
    <FormCard title="Partner preferences" subtitle="Must Haves are strict two-way filters; every other preference raises a match's compatibility score.">
      <FieldRow>
        <TextField label="Minimum age" value={form.values.minAge} onChangeText={form.bind('minAge')} keyboardType="number-pad" maxLength={2} />
        <TextField label="Maximum age" value={form.values.maxAge} onChangeText={form.bind('maxAge')} keyboardType="number-pad" maxLength={2} />
        <TextField label="Minimum height (cm)" value={form.values.minHeight} onChangeText={form.bind('minHeight')} keyboardType="number-pad" maxLength={3} />
        <TextField label="Maximum height (cm)" value={form.values.maxHeight} onChangeText={form.bind('maxHeight')} keyboardType="number-pad" maxLength={3} />
      </FieldRow>
      <ChoiceChips label="Marital status" options={profileOptions.maritalStatuses} selected={form.values.maritalStatuses} onChange={form.bind('maritalStatuses')} allowsMultiple />
      <ChoiceChips label="Religion" options={profileOptions.religions} selected={form.values.religions} onChange={form.bind('religions')} allowsMultiple />
      <ChoiceChips label="City" options={profileOptions.cities} selected={form.values.cities} onChange={form.bind('cities')} allowsMultiple />
      <ChoiceChips label="Education" options={profileOptions.educations} selected={form.values.educations} onChange={form.bind('educations')} allowsMultiple />
      <ChoiceChips label="Mother tongue" options={profileOptions.motherTongues} selected={form.values.motherTongues} onChange={form.bind('motherTongues')} allowsMultiple />
      <ChoiceChips label="Must Have (never show profiles that miss these)" options={profileOptions.mustHaves} selected={form.values.mustHaves} onChange={form.bind('mustHaves')} allowsMultiple />
      <StepFooter isSaving={saver.isPending} error={describeError(saver.error)} onSave={() => saver.mutate(mapPreferencesRequest(form.values), { onSuccess: onSaved })} />
    </FormCard>
  );
}
