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
        <TextField label="Sub-community" value={form.values.subCommunity} onChangeText={form.bind('subCommunity')} />
        <TextField label="Caste" value={form.values.caste} onChangeText={form.bind('caste')} />
      </FieldRow>
      <FieldRow>
        <TextField label="Gotra" value={form.values.gotra} onChangeText={form.bind('gotra')} />
        <TextField label="Religious practice" value={form.values.religiousPractice} onChangeText={form.bind('religiousPractice')} hint="Community details are private by default." />
      </FieldRow>
      <ChoiceChips label="Diet" options={profileOptions.diets} selected={form.values.diet} onChange={form.bind('diet')} />
      <ChoiceChips label="Smoking" options={profileOptions.habits} selected={form.values.smoking} onChange={form.bind('smoking')} />
      <ChoiceChips label="Drinking" options={profileOptions.habits} selected={form.values.drinking} onChange={form.bind('drinking')} />
      <ChoiceChips label="Use horoscope matching" options={profileOptions.horoscopeChoices} selected={form.values.horoscopeOptIn} onChange={form.bind('horoscopeOptIn')} />
      <ChoiceChips label="Birth star (nakshatra)" options={profileOptions.birthStars} selected={form.values.birthStar} onChange={form.bind('birthStar')} />
      <ChoiceChips label="Fitness" options={profileOptions.fitnessLevels} selected={form.values.fitnessLevel} onChange={form.bind('fitnessLevel')} />
      <FieldRow>
        <TextField label="Hobbies" value={form.values.hobbies} onChangeText={form.bind('hobbies')} multiline maxLength={1000} />
        <TextField label="Interests" value={form.values.interests} onChangeText={form.bind('interests')} multiline maxLength={1000} />
      </FieldRow>
      <TextField label="About me" value={form.values.aboutMe} onChangeText={form.bind('aboutMe')} multiline maxLength={3000} hint="At least 50 characters raises your profile quality." />
      <StepFooter isSaving={saver.isPending} error={describeError(saver.error)} onSave={() => saver.mutate(mapLifestyleRequest(form.values), { onSuccess: onSaved })} />
    </FormCard>
  );
}
