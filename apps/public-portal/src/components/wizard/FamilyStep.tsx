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
      <FieldRow>
        <TextField label="Brothers" value={form.values.brothers} onChangeText={form.bind('brothers')} keyboardType="number-pad" maxLength={2} />
        <TextField label="Married brothers" value={form.values.marriedBrothers} onChangeText={form.bind('marriedBrothers')} keyboardType="number-pad" maxLength={2} />
        <TextField label="Sisters" value={form.values.sisters} onChangeText={form.bind('sisters')} keyboardType="number-pad" maxLength={2} />
        <TextField label="Married sisters" value={form.values.marriedSisters} onChangeText={form.bind('marriedSisters')} keyboardType="number-pad" maxLength={2} />
      </FieldRow>
      <ChoiceChips label="Family type" options={profileOptions.familyTypes} selected={form.values.familyType} onChange={form.bind('familyType')} />
      <ChoiceChips label="Family values" options={profileOptions.familyValues} selected={form.values.familyValues} onChange={form.bind('familyValues')} />
      <ChoiceChips label="Family status" options={profileOptions.familyStatuses} selected={form.values.familyStatus} onChange={form.bind('familyStatus')} />
      <ChoiceChips label="Family income" options={profileOptions.incomeRanges} selected={form.values.familyIncome} onChange={form.bind('familyIncome')} />
      <TextField label="Native place" value={form.values.nativePlace} onChangeText={form.bind('nativePlace')} />
      <TextField label="About the family" value={form.values.description} onChangeText={form.bind('description')} multiline maxLength={2000} />
      <StepFooter isSaving={saver.isPending} error={describeError(saver.error)} onSave={() => saver.mutate(mapFamilyRequest(form.values), { onSuccess: onSaved })} />
    </FormCard>
  );
}
