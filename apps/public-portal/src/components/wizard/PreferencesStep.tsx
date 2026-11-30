import { useState } from 'react';
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { preferencesApi } from '@matrimony/api-client';
import { ChoiceChips, FormCard, TextField } from '@matrimony/ui';
import { profileOptions } from '../../constants/profileOptions';
import { describeError } from '../../helpers/describeError';
import { toNumberOrNull } from '../../helpers/toNumberOrNull';
import { useMyPreferences } from '../../hooks/useMyPreferences';
import type { WizardStepProps } from '../../types/WizardStepProps';
import { FieldRow } from '../FieldRow';
import { StepFooter } from '../StepFooter';

export function PreferencesStep({ onSaved }: WizardStepProps) {
  const queryClient = useQueryClient();
  const existing = useMyPreferences().data;
  const [minAge, setMinAge] = useState(existing?.minAge ? String(existing.minAge) : '');
  const [maxAge, setMaxAge] = useState(existing?.maxAge ? String(existing.maxAge) : '');
  const [minHeight, setMinHeight] = useState(existing?.minHeightCm ? String(existing.minHeightCm) : '');
  const [maxHeight, setMaxHeight] = useState(existing?.maxHeightCm ? String(existing.maxHeightCm) : '');
  const [religions, setReligions] = useState<string[]>(existing?.religions ?? []);
  const [motherTongues, setMotherTongues] = useState<string[]>(existing?.motherTongues ?? []);
  const [cities, setCities] = useState<string[]>(existing?.cities ?? []);
  const [educations, setEducations] = useState<string[]>(existing?.educations ?? []);
  const [maritalStatuses, setMaritalStatuses] = useState<string[]>(existing?.maritalStatuses ?? []);

  const saver = useMutation({
    mutationFn: preferencesApi.saveMine,
    onSuccess: (saved) => queryClient.setQueryData(['preferences', 'me'], saved),
  });

  const save = () =>
    saver.mutate(
      {
        minAge: toNumberOrNull(minAge),
        maxAge: toNumberOrNull(maxAge),
        minHeightCm: toNumberOrNull(minHeight),
        maxHeightCm: toNumberOrNull(maxHeight),
        religions,
        motherTongues,
        cities,
        educations,
        maritalStatuses,
      },
      { onSuccess: onSaved },
    );

  return (
    <FormCard title="Partner preferences" subtitle="Age and marital status are must-haves; religion, city, education and language rank your matches.">
      <FieldRow>
        <TextField label="Minimum age" value={minAge} onChangeText={setMinAge} keyboardType="number-pad" maxLength={2} />
        <TextField label="Maximum age" value={maxAge} onChangeText={setMaxAge} keyboardType="number-pad" maxLength={2} />
        <TextField label="Minimum height (cm)" value={minHeight} onChangeText={setMinHeight} keyboardType="number-pad" maxLength={3} />
        <TextField label="Maximum height (cm)" value={maxHeight} onChangeText={setMaxHeight} keyboardType="number-pad" maxLength={3} />
      </FieldRow>
      <ChoiceChips label="Marital status" options={profileOptions.maritalStatuses} selected={maritalStatuses} onChange={setMaritalStatuses} allowsMultiple />
      <ChoiceChips label="Religion" options={profileOptions.religions} selected={religions} onChange={setReligions} allowsMultiple />
      <ChoiceChips label="City" options={profileOptions.cities} selected={cities} onChange={setCities} allowsMultiple />
      <ChoiceChips label="Education" options={profileOptions.educations} selected={educations} onChange={setEducations} allowsMultiple />
      <ChoiceChips label="Mother tongue" options={profileOptions.motherTongues} selected={motherTongues} onChange={setMotherTongues} allowsMultiple />
      <StepFooter isSaving={saver.isPending} error={describeError(saver.error)} onSave={save} />
    </FormCard>
  );
}
