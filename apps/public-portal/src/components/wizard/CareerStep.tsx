import { ChoiceChips, FormCard, TextField, describeError, useFormState } from '@matrimony/ui';
import { profileOptions } from '../../constants/profileOptions';
import { useSaveSection } from '../../hooks/useSaveSection';
import { mapCareerForm, mapCareerRequest } from '../../mappers/careerFormMapper';
import type { WizardStepProps } from '../../types/WizardStepProps';
import { FieldRow } from '../FieldRow';
import { StepFooter } from '../StepFooter';

export function CareerStep({ profile, onSaved }: WizardStepProps) {
  const form = useFormState(mapCareerForm(profile));
  const saver = useSaveSection('career');
  return (
    <FormCard title="Education and career" subtitle="Highest qualification, work and income range.">
      <ChoiceChips label="Highest education" options={profileOptions.educations} selected={form.values.education} onChange={form.bind('education')} />
      <FieldRow>
        <TextField label="Field of study" value={form.values.educationField} onChangeText={form.bind('educationField')} />
        <TextField label="Occupation" value={form.values.occupation} onChangeText={form.bind('occupation')} />
        <TextField label="Employer" value={form.values.employer} onChangeText={form.bind('employer')} />
      </FieldRow>
      <ChoiceChips label="Annual income" options={profileOptions.incomeRanges} selected={form.values.income} onChange={form.bind('income')} />
      <StepFooter isSaving={saver.isPending} error={describeError(saver.error)} onSave={() => saver.mutate(mapCareerRequest(form.values), { onSuccess: onSaved })} />
    </FormCard>
  );
}
