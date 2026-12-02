import { ChoiceChips, FormCard, Notice, TextField, describeError, useFormState } from '@matrimony/ui';
import { profileOptions } from '../../constants/profileOptions';
import { useSaveSection } from '../../hooks/useSaveSection';
import { mapHoroscopeForm, mapHoroscopeRequest } from '../../mappers/horoscopeFormMapper';
import type { WizardStepProps } from '../../types/WizardStepProps';
import { FieldRow } from '../FieldRow';
import { StepFooter } from '../StepFooter';

export function HoroscopeStep({ profile, onSaved }: WizardStepProps) {
  const form = useFormState(mapHoroscopeForm(profile));
  const saver = useSaveSection('horoscope');
  return (
    <FormCard title="Horoscope" subtitle="Optional. Birth time and place stay private; matches see rashi, nakshatra and manglik status only.">
      <ChoiceChips label="Horoscope available" options={profileOptions.horoscopeChoices} selected={form.values.isAvailable} onChange={form.bind('isAvailable')} />
      <FieldRow>
        <TextField label="Birth time" value={form.values.birthTime} onChangeText={form.bind('birthTime')} placeholder="HH:MM" maxLength={5} />
        <TextField label="Birth place" value={form.values.birthPlace} onChangeText={form.bind('birthPlace')} />
      </FieldRow>
      <ChoiceChips label="Birth time accuracy" options={profileOptions.birthTimeAccuracies} selected={form.values.birthTimeAccuracy} onChange={form.bind('birthTimeAccuracy')} />
      {form.values.birthTimeAccuracy.includes('Approximate') && <Notice tone="info" title="Approximate birth time" message="Horoscope matching will mark results from an approximate time as uncertain." />}
      <ChoiceChips label="Rashi" options={profileOptions.rashis} selected={form.values.rashi} onChange={form.bind('rashi')} />
      <ChoiceChips label="Pada" options={profileOptions.padas} selected={form.values.pada} onChange={form.bind('pada')} />
      <ChoiceChips label="Manglik" options={profileOptions.manglikStatuses} selected={form.values.manglikStatus} onChange={form.bind('manglikStatus')} />
      <TextField label="Notes" value={form.values.notes} onChangeText={form.bind('notes')} multiline maxLength={1000} />
      <StepFooter isSaving={saver.isPending} error={describeError(saver.error)} onSave={() => saver.mutate(mapHoroscopeRequest(form.values), { onSuccess: onSaved })} />
    </FormCard>
  );
}
