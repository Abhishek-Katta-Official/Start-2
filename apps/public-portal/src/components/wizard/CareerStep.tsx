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
      <ChoiceChips label="Employment type" options={profileOptions.employmentTypes} selected={form.values.employmentType} onChange={form.bind('employmentType')} />
      <FieldRow>
        <TextField label="Job title" value={form.values.jobTitle} onChangeText={form.bind('jobTitle')} />
        <TextField label="Industry" value={form.values.industry} onChangeText={form.bind('industry')} />
      </FieldRow>
      <FieldRow>
        <TextField label="Work city" value={form.values.workCity} onChangeText={form.bind('workCity')} />
        <TextField label="Work country" value={form.values.workCountry} onChangeText={form.bind('workCountry')} />
      </FieldRow>
      <ChoiceChips label="Annual income range" options={profileOptions.incomeRanges} selected={form.values.income} onChange={form.bind('income')} />
      <ChoiceChips label="How others see your income" options={profileOptions.incomeDisclosures} selected={form.values.incomeDisclosure} onChange={form.bind('incomeDisclosure')} />
      <FieldRow>
        <TextField label="Currency" value={form.values.incomeCurrency} onChangeText={form.bind('incomeCurrency')} maxLength={3} />
        <TextField label="Minimum income" value={form.values.incomeMinimum} onChangeText={form.bind('incomeMinimum')} keyboardType="number-pad" hint="Exact amounts are never shown to other members." />
        <TextField label="Maximum income" value={form.values.incomeMaximum} onChangeText={form.bind('incomeMaximum')} keyboardType="number-pad" />
      </FieldRow>
      <StepFooter isSaving={saver.isPending} error={describeError(saver.error)} onSave={() => saver.mutate(mapCareerRequest(form.values), { onSuccess: onSaved })} />
    </FormCard>
  );
}
