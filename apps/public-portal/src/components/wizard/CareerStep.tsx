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

export function CareerStep({ profile, onSaved }: WizardStepProps) {
  const career = profile?.career;
  const [education, setEducation] = useState<string[]>(career?.highestEducation ? [career.highestEducation] : []);
  const [educationField, setEducationField] = useState(career?.educationField ?? '');
  const [occupation, setOccupation] = useState(career?.occupation ?? '');
  const [employer, setEmployer] = useState(career?.employer ?? '');
  const [income, setIncome] = useState<string[]>(career?.annualIncomeRange ? [career.annualIncomeRange] : []);
  const saver = useSaveSection('career');
  const save = () => saver.mutate({
      highestEducation: firstOrNull(education),
      educationField,
      occupation,
      employer,
      annualIncomeRange: firstOrNull(income),
    }, { onSuccess: onSaved });

  return (
    <FormCard title="Education and career" subtitle="Highest qualification, work and income range.">
      <ChoiceChips label="Highest education" options={profileOptions.educations} selected={education} onChange={setEducation} />
      <FieldRow>
        <TextField label="Field of study" value={educationField} onChangeText={setEducationField} />
        <TextField label="Occupation" value={occupation} onChangeText={setOccupation} />
        <TextField label="Employer" value={employer} onChangeText={setEmployer} />
      </FieldRow>
      <ChoiceChips label="Annual income" options={profileOptions.incomeRanges} selected={income} onChange={setIncome} />
      <StepFooter isSaving={saver.isPending} error={describeError(saver.error)} onSave={save} />
    </FormCard>
  );
}
