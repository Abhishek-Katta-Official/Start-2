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

export function BasicStep({ profile, onSaved }: WizardStepProps) {
  const basic = profile?.basic;
  const [firstName, setFirstName] = useState(basic?.firstName ?? '');
  const [lastName, setLastName] = useState(basic?.lastName ?? '');
  const [gender, setGender] = useState<string[]>(basic?.gender ? [basic.gender] : []);
  const [dateOfBirth, setDateOfBirth] = useState(basic?.dateOfBirth ?? '');
  const [maritalStatus, setMaritalStatus] = useState<string[]>(basic?.maritalStatus ? [basic.maritalStatus] : []);
  const saver = useSaveSection('basic');
  const save = () => saver.mutate({
      firstName,
      lastName,
      gender: firstOrNull(gender),
      dateOfBirth: dateOfBirth || null,
      maritalStatus: firstOrNull(maritalStatus),
    }, { onSuccess: onSaved });

  return (
    <FormCard title="Basic information" subtitle="Who is this profile for? Mandatory fields are marked with *.">
      <FieldRow>
        <TextField label="First name *" value={firstName} onChangeText={setFirstName} />
        <TextField label="Last name *" value={lastName} onChangeText={setLastName} />
      </FieldRow>
      <ChoiceChips label="Gender *" options={profileOptions.genders} selected={gender} onChange={setGender} />
      <TextField label="Date of birth *" value={dateOfBirth} onChangeText={setDateOfBirth} placeholder="YYYY-MM-DD" hint="Women 18+, men 21+." />
      <ChoiceChips label="Marital status *" options={profileOptions.maritalStatuses} selected={maritalStatus} onChange={setMaritalStatus} />
      <StepFooter isSaving={saver.isPending} error={describeError(saver.error)} onSave={save} />
    </FormCard>
  );
}
