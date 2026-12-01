import { ChoiceChips, FormCard, TextField, describeError, useFormState } from '@matrimony/ui';
import { profileOptions } from '../../constants/profileOptions';
import { useSaveSection } from '../../hooks/useSaveSection';
import { mapFamilyForm, mapFamilyRequest } from '../../mappers/familyFormMapper';
import type { WizardStepProps } from '../../types/WizardStepProps';
import { FieldRow } from '../FieldRow';
import { StepFooter } from '../StepFooter';

export function FamilyStep({ profile, onSaved }: WizardStepProps) {
  const form = useFormState(mapFamilyForm(profile));
  const saver = useSaveSection('family');
  return (
    <FormCard title="Family details" subtitle="Families matter in a premium bureau. Share what you are comfortable with.">
      <FieldRow>
        <TextField label="Father's name" value={form.values.fatherName} onChangeText={form.bind('fatherName')} />
        <TextField label="Father's occupation" value={form.values.fatherOccupation} onChangeText={form.bind('fatherOccupation')} />
      </FieldRow>
      <FieldRow>
        <TextField label="Mother's name" value={form.values.motherName} onChangeText={form.bind('motherName')} />
        <TextField label="Mother's occupation" value={form.values.motherOccupation} onChangeText={form.bind('motherOccupation')} />
      </FieldRow>
      <TextField label="Number of siblings" value={form.values.siblings} onChangeText={form.bind('siblings')} keyboardType="number-pad" maxLength={2} />
      <ChoiceChips label="Family type" options={profileOptions.familyTypes} selected={form.values.familyType} onChange={form.bind('familyType')} />
      <ChoiceChips label="Family values" options={profileOptions.familyValues} selected={form.values.familyValues} onChange={form.bind('familyValues')} />
      <StepFooter isSaving={saver.isPending} error={describeError(saver.error)} onSave={() => saver.mutate(mapFamilyRequest(form.values), { onSuccess: onSaved })} />
    </FormCard>
  );
}
