import { ChoiceChips, FormCard, TextField, describeError, useFormState } from '@matrimony/ui';
import { profileOptions } from '../../constants/profileOptions';
import { useSaveSection } from '../../hooks/useSaveSection';
import { mapBasicForm, mapBasicRequest } from '../../mappers/basicFormMapper';
import type { WizardStepProps } from '../../types/WizardStepProps';
import { FieldRow } from '../FieldRow';
import { StepFooter } from '../StepFooter';

export function BasicStep({ profile, onSaved }: WizardStepProps) {
  const form = useFormState(mapBasicForm(profile));
  const saver = useSaveSection('basic');
  return (
    <FormCard title="Basic information" subtitle="Who is this profile for? Mandatory fields are marked with *.">
      <FieldRow>
        <TextField label="First name *" value={form.values.firstName} onChangeText={form.bind('firstName')} />
        <TextField label="Last name *" value={form.values.lastName} onChangeText={form.bind('lastName')} />
      </FieldRow>
      <ChoiceChips label="Gender *" options={profileOptions.genders} selected={form.values.gender} onChange={form.bind('gender')} />
      <TextField label="Date of birth *" value={form.values.dateOfBirth} onChangeText={form.bind('dateOfBirth')} placeholder="YYYY-MM-DD" hint="Women 18+, men 21+." />
      <ChoiceChips label="Marital status *" options={profileOptions.maritalStatuses} selected={form.values.maritalStatus} onChange={form.bind('maritalStatus')} />
      <StepFooter isSaving={saver.isPending} error={describeError(saver.error)} onSave={() => saver.mutate(mapBasicRequest(form.values), { onSuccess: onSaved })} />
    </FormCard>
  );
}
