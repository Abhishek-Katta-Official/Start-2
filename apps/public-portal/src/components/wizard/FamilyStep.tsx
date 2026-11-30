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

export function FamilyStep({ profile, onSaved }: WizardStepProps) {
  const family = profile?.family;
  const [fatherName, setFatherName] = useState(family?.fatherName ?? '');
  const [fatherOccupation, setFatherOccupation] = useState(family?.fatherOccupation ?? '');
  const [motherName, setMotherName] = useState(family?.motherName ?? '');
  const [motherOccupation, setMotherOccupation] = useState(family?.motherOccupation ?? '');
  const [siblings, setSiblings] = useState(family?.siblingCount != null ? String(family.siblingCount) : '');
  const [familyType, setFamilyType] = useState<string[]>(family?.familyType ? [family.familyType] : []);
  const [familyValues, setFamilyValues] = useState<string[]>(family?.familyValues ? [family.familyValues] : []);
  const saver = useSaveSection('family');
  const save = () => saver.mutate({
      fatherName,
      fatherOccupation,
      motherName,
      motherOccupation,
      siblingCount: toNumberOrNull(siblings),
      familyType: firstOrNull(familyType),
      familyValues: firstOrNull(familyValues),
    }, { onSuccess: onSaved });

  return (
    <FormCard title="Family details" subtitle="Families matter in a premium bureau. Share what you are comfortable with.">
      <FieldRow>
        <TextField label="Father's name" value={fatherName} onChangeText={setFatherName} />
        <TextField label="Father's occupation" value={fatherOccupation} onChangeText={setFatherOccupation} />
      </FieldRow>
      <FieldRow>
        <TextField label="Mother's name" value={motherName} onChangeText={setMotherName} />
        <TextField label="Mother's occupation" value={motherOccupation} onChangeText={setMotherOccupation} />
      </FieldRow>
      <TextField label="Number of siblings" value={siblings} onChangeText={setSiblings} keyboardType="number-pad" maxLength={2} />
      <ChoiceChips label="Family type" options={profileOptions.familyTypes} selected={familyType} onChange={setFamilyType} />
      <ChoiceChips label="Family values" options={profileOptions.familyValues} selected={familyValues} onChange={setFamilyValues} />
      <StepFooter isSaving={saver.isPending} error={describeError(saver.error)} onSave={save} />
    </FormCard>
  );
}
