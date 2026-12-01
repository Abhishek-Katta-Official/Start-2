import { ChoiceChips, FormCard, TextField, describeError, useFormState } from '@matrimony/ui';
import { profileOptions } from '../../constants/profileOptions';
import { useSaveSection } from '../../hooks/useSaveSection';
import { mapLifestyleForm, mapLifestyleRequest } from '../../mappers/lifestyleFormMapper';
import type { WizardStepProps } from '../../types/WizardStepProps';
import { FieldRow } from '../FieldRow';
import { StepFooter } from '../StepFooter';

export function LifestyleStep({ profile, onSaved }: WizardStepProps) {
  const form = useFormState(mapLifestyleForm(profile));
  const saver = useSaveSection('lifestyle');
  return (
    <FormCard title="Lifestyle and religion" subtitle="Religion is mandatory; everything else helps matching.">
      <ChoiceChips label="Religion *" options={profileOptions.religions} selected={form.values.religion} onChange={form.bind('religion')} />
      <FieldRow>
        <TextField label="Community" value={form.values.community} onChangeText={form.bind('community')} />
        <TextField label="Caste" value={form.values.caste} onChangeText={form.bind('caste')} />
      </FieldRow>
      <ChoiceChips label="Diet" options={profileOptions.diets} selected={form.values.diet} onChange={form.bind('diet')} />
      <ChoiceChips label="Smoking" options={profileOptions.habits} selected={form.values.smoking} onChange={form.bind('smoking')} />
      <ChoiceChips label="Drinking" options={profileOptions.habits} selected={form.values.drinking} onChange={form.bind('drinking')} />
      <ChoiceChips label="Use horoscope matching" options={profileOptions.horoscopeChoices} selected={form.values.horoscopeOptIn} onChange={form.bind('horoscopeOptIn')} />
      <ChoiceChips label="Birth star (nakshatra)" options={profileOptions.birthStars} selected={form.values.birthStar} onChange={form.bind('birthStar')} />
      <TextField label="About me"value={form.values.aboutMe} onChangeText={form.bind('aboutMe')} multiline maxLength={2000} />
      <StepFooter isSaving={saver.isPending} error={describeError(saver.error)} onSave={() => saver.mutate(mapLifestyleRequest(form.values), { onSuccess: onSaved })} />
    </FormCard>
  );
}
