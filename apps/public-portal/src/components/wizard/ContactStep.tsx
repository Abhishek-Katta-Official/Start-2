import { ChoiceChips, FormCard, TextField, describeError, useFormState } from '@matrimony/ui';
import { profileOptions } from '../../constants/profileOptions';
import { useSaveSection } from '../../hooks/useSaveSection';
import { mapContactForm, mapContactRequest } from '../../mappers/contactFormMapper';
import type { WizardStepProps } from '../../types/WizardStepProps';
import { FieldRow } from '../FieldRow';
import { StepFooter } from '../StepFooter';

export function ContactStep({ profile, onSaved }: WizardStepProps) {
  const form = useFormState(mapContactForm(profile));
  const saver = useSaveSection('contact');
  return (
    <FormCard title="Contact and privacy" subtitle="Contact details are never shown to other members in this phase.">
      <FieldRow>
        <TextField label="Email" value={form.values.contactEmail} onChangeText={form.bind('contactEmail')} keyboardType="email-address" />
        <TextField label="Alternate phone" value={form.values.alternatePhone} onChangeText={form.bind('alternatePhone')} keyboardType="phone-pad" />
      </FieldRow>
      <ChoiceChips label="Show my income as" options={profileOptions.incomeVisibility} selected={form.values.incomeVisibility} onChange={form.bind('incomeVisibility')} />
      <StepFooter isSaving={saver.isPending} error={describeError(saver.error)} onSave={() => saver.mutate(mapContactRequest(form.values), { onSuccess: onSaved })} />
    </FormCard>
  );
}
