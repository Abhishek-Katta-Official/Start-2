import { ChoiceChips, FormCard, InfoCard, Notice, PremiumButton, ResponsiveGrid, TextField, describeError, useFormState } from '@matrimony/ui';
import { horoscopeChoices, weightFields } from '../../constants/weightFields';
import { useRecalculateAll } from '../../hooks/useRecalculateAll';
import { useSaveScoringSettings } from '../../hooks/useSaveScoringSettings';
import { mapScoringSettingsForm, mapScoringSettingsRequest, sumWeights } from '../../mappers/scoringSettingsFormMapper';
import type { ScoringSettingsFormProps } from '../../types/ScoringSettingsFormProps';

export function ScoringSettingsForm({ settings }: ScoringSettingsFormProps) {
  const form = useFormState(mapScoringSettingsForm(settings));
  const saver = useSaveScoringSettings();
  const recalculator = useRecalculateAll();
  return (
    <>
      <FormCard title="Scoring weights" subtitle="Points a candidate earns for each matching dimension. Changes apply on the next recalculation.">
        <ResponsiveGrid>
          {weightFields.map((field) => (
            <TextField key={field.key} label={field.label} value={form.values[field.key]} onChangeText={form.bind(field.key)} keyboardType="number-pad" maxLength={3} />
          ))}
        </ResponsiveGrid>
        <InfoCard title="Total" value={`${sumWeights(form.values)} points`} description="Horoscope points count only when both members opted in." />
      </FormCard>
      <FormCard title="Rules" subtitle="Horoscope matching and how many recommendations members get per day.">
        <ChoiceChips label="Horoscope matching" options={horoscopeChoices} selected={form.values.horoscopeMatching} onChange={form.bind('horoscopeMatching')} />
        <TextField label="Daily recommendations per member" value={form.values.dailyRecommendationLimit} onChangeText={form.bind('dailyRecommendationLimit')} keyboardType="number-pad" maxLength={3} />
        {saver.isSuccess && <Notice tone="success" title="Saved. Members get recalculated recommendations the next time they open Matches." />}
        {saver.error && <Notice tone="danger" title={describeError(saver.error) ?? ''} />}
        <PremiumButton label={saver.isPending ? 'Saving…' : 'Save settings'} variant="gold" onPress={() => saver.mutate(mapScoringSettingsRequest(form.values))} />
      </FormCard>
      <FormCard title="Recalculate now" subtitle="Runs the nightly job immediately for every published member.">
        {recalculator.data && <Notice tone="success" title={`${recalculator.data.recommendationCount} recommendations for ${recalculator.data.memberCount} members`} />}
        {recalculator.error && <Notice tone="danger" title={describeError(recalculator.error) ?? ''} />}
        <PremiumButton label={recalculator.isPending ? 'Recalculating…' : 'Recalculate all'} variant="secondary" onPress={() => recalculator.mutate()} />
      </FormCard>
    </>
  );
}
