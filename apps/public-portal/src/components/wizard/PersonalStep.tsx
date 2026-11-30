import { useState } from 'react';
import { ChoiceChips, FormCard, TextField } from '@matrimony/ui';
import { profileOptions } from '../../constants/profileOptions';
import { describeError } from '../../helpers/describeError';
import { firstOrNull } from '../../helpers/firstOrNull';
import { toNumberOrNull } from '../../helpers/toNumberOrNull';
import { useSaveSection } from '../../hooks/useSaveSection';
import type { WizardStepProps } from '../../types/WizardStepProps';
import { FieldRow } from '../FieldRow';
import { StepFooter } from '../StepFooter';

export function PersonalStep({ profile, onSaved }: WizardStepProps) {
  const personal = profile?.personal;
  const [height, setHeight] = useState(personal?.heightCm ? String(personal.heightCm) : '');
  const [motherTongue, setMotherTongue] = useState<string[]>(personal?.motherTongue ? [personal.motherTongue] : []);
  const [country, setCountry] = useState(personal?.country ?? 'India');
  const [state, setState] = useState<string[]>(personal?.state ? [personal.state] : []);
  const [city, setCity] = useState<string[]>(personal?.city ? [personal.city] : []);
  const saver = useSaveSection('personal');
  const save = () => saver.mutate({
      heightCm: toNumberOrNull(height),
      motherTongue: firstOrNull(motherTongue),
      country: country || null,
      state: firstOrNull(state),
      city: firstOrNull(city),
    }, { onSuccess: onSaved });

  return (
    <FormCard title="Personal details" subtitle="Height, language and where the candidate lives.">
      <FieldRow>
        <TextField label="Height in cm *" value={height} onChangeText={setHeight} keyboardType="number-pad" maxLength={3} />
        <TextField label="Country *" value={country} onChangeText={setCountry} />
      </FieldRow>
      <ChoiceChips label="Mother tongue *" options={profileOptions.motherTongues} selected={motherTongue} onChange={setMotherTongue} />
      <ChoiceChips label="State *" options={profileOptions.states} selected={state} onChange={setState} />
      <ChoiceChips label="City *" options={profileOptions.cities} selected={city} onChange={setCity} />
      <StepFooter isSaving={saver.isPending} error={describeError(saver.error)} onSave={save} />
    </FormCard>
  );
}
