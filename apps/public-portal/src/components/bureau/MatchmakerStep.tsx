import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { ChoiceChips, FormCard, InfoCard, ResponsiveGrid } from '@matrimony/ui';
import type { MatchmakerStepProps } from '../../types/MatchmakerStepProps';

export function MatchmakerStep({ selection }: MatchmakerStepProps) {
  return (
    <FormCard title="2. Choose a matchmaker" subtitle="One expert owns your search.">
      {selection.matchmakers.isPending && <ActivityIndicator color={colors.primary} />}
      <ChoiceChips label="Matchmaker" options={selection.matchmakers.data?.map((item) => item.displayName) ?? []} selected={selection.selectedNames} onChange={selection.select} />
      {selection.matchmaker && (
        <ResponsiveGrid>
          <InfoCard title="Experience" value={`${selection.matchmaker.yearsOfExperience} years`} accentColor={colors.gold} />
          <InfoCard title="Languages" value={selection.matchmaker.languages} accentColor={colors.accentPlum} />
        </ResponsiveGrid>
      )}
    </FormCard>
  );
}
