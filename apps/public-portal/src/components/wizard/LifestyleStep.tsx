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

export function LifestyleStep({ profile, onSaved }: WizardStepProps) {
  const lifestyle = profile?.lifestyle;
  const [religion, setReligion] = useState<string[]>(lifestyle?.religion ? [lifestyle.religion] : []);
  const [community, setCommunity] = useState(lifestyle?.community ?? '');
  const [caste, setCaste] = useState(lifestyle?.caste ?? '');
  const [diet, setDiet] = useState<string[]>(lifestyle?.diet ? [lifestyle.diet] : []);
  const [smoking, setSmoking] = useState<string[]>(lifestyle?.smoking ? [lifestyle.smoking] : []);
  const [drinking, setDrinking] = useState<string[]>(lifestyle?.drinking ? [lifestyle.drinking] : []);
  const [aboutMe, setAboutMe] = useState(lifestyle?.aboutMe ?? '');
  const saver = useSaveSection('lifestyle');
  const save = () => saver.mutate({
      religion: firstOrNull(religion),
      community,
      caste,
      diet: firstOrNull(diet),
      smoking: firstOrNull(smoking),
      drinking: firstOrNull(drinking),
      aboutMe,
    }, { onSuccess: onSaved });

  return (
    <FormCard title="Lifestyle and religion" subtitle="Religion is mandatory; everything else helps matching.">
      <ChoiceChips label="Religion *" options={profileOptions.religions} selected={religion} onChange={setReligion} />
      <FieldRow>
        <TextField label="Community" value={community} onChangeText={setCommunity} />
        <TextField label="Caste" value={caste} onChangeText={setCaste} />
      </FieldRow>
      <ChoiceChips label="Diet" options={profileOptions.diets} selected={diet} onChange={setDiet} />
      <ChoiceChips label="Smoking" options={profileOptions.habits} selected={smoking} onChange={setSmoking} />
      <ChoiceChips label="Drinking" options={profileOptions.habits} selected={drinking} onChange={setDrinking} />
      <TextField label="About me" value={aboutMe} onChangeText={setAboutMe} multiline maxLength={2000} />
      <StepFooter isSaving={saver.isPending} error={describeError(saver.error)} onSave={save} />
    </FormCard>
  );
}
