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

export function ContactStep({ profile, onSaved }: WizardStepProps) {
  const contact = profile?.contact;
  const [contactEmail, setContactEmail] = useState(contact?.contactEmail ?? '');
  const [alternatePhone, setAlternatePhone] = useState(contact?.alternatePhone ?? '');
  const [incomeVisibility, setIncomeVisibility] = useState<string[]>(contact?.incomeVisibility ? [contact.incomeVisibility] : ['Range']);
  const saver = useSaveSection('contact');
  const save = () => saver.mutate({
      contactEmail,
      alternatePhone,
      incomeVisibility: firstOrNull(incomeVisibility),
    }, { onSuccess: onSaved });

  return (
    <FormCard title="Contact and privacy" subtitle="Contact details are never shown to other members in this phase.">
      <FieldRow>
        <TextField label="Email" value={contactEmail} onChangeText={setContactEmail} keyboardType="email-address" />
        <TextField label="Alternate phone" value={alternatePhone} onChangeText={setAlternatePhone} keyboardType="phone-pad" />
      </FieldRow>
      <ChoiceChips label="Show my income as" options={profileOptions.incomeVisibility} selected={incomeVisibility} onChange={setIncomeVisibility} />
      <StepFooter isSaving={saver.isPending} error={describeError(saver.error)} onSave={save} />
    </FormCard>
  );
}
