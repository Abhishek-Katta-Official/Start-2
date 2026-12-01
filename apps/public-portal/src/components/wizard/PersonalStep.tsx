import { ChoiceChips, FormCard, TextField, describeError, useFormState } from '@matrimony/ui';
import { profileOptions } from '../../constants/profileOptions';
import { useSaveSection } from '../../hooks/useSaveSection';
import { mapPersonalForm, mapPersonalRequest } from '../../mappers/personalFormMapper';
import type { WizardStepProps } from '../../types/WizardStepProps';
import { FieldRow } from '../FieldRow';
import { StepFooter } from '../StepFooter';

export function PersonalStep({ profile, onSaved }: WizardStepProps) {
  const form = useFormState(mapPersonalForm(profile));
  const saver = useSaveSection('personal');
  return (
    <FormCard title="Personal details" subtitle="Height, language and where the candidate lives.">
      <FieldRow>
        <TextField label="Height in cm *" value={form.values.height} onChangeText={form.bind('height')} keyboardType="number-pad" maxLength={3} />
        <TextField label="Country *" value={form.values.country} onChangeText={form.bind('country')} />
      </FieldRow>
      <ChoiceChips label="Mother tongue *" options={profileOptions.motherTongues} selected={form.values.motherTongue} onChange={form.bind('motherTongue')} />
      <ChoiceChips label="State *" options={profileOptions.states} selected={form.values.state} onChange={form.bind('state')} />
      <ChoiceChips label="City *" options={profileOptions.cities} selected={form.values.city} onChange={form.bind('city')} />
      <StepFooter isSaving={saver.isPending} error={describeError(saver.error)} onSave={() => saver.mutate(mapPersonalRequest(form.values), { onSuccess: onSaved })} />
    </FormCard>
  );
}
