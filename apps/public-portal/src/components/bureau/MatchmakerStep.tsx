import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { SelectField, FormCard, InfoCard, Notice, ResponsiveGrid } from '@matrimony/ui';
import { toMatchmakerLabel } from '../../helpers/toMatchmakerLabel';
import type { MatchmakerStepProps } from '../../types/MatchmakerStepProps';

export function MatchmakerStep({ selection }: MatchmakerStepProps) {
  return (
    <FormCard title="2. Choose a matchmaker" subtitle="One expert owns your search.">
      {selection.matchmakers.isPending && <ActivityIndicator color={colors.primary} />}
      <SelectField label="Matchmaker" options={selection.matchmakers.data?.map(toMatchmakerLabel) ?? []} selected={selection.selectedNames} onChange={selection.select} />
      {selection.isChosenFull && <Notice tone="warning" title="No room right now" message="This matchmaker cannot take more members. Please choose another." />}
      {selection.matchmaker && (
        <ResponsiveGrid>
          <InfoCard title="Experience" value={`${selection.matchmaker.yearsOfExperience} years`} accentColor={colors.gold} />
          <InfoCard title="Languages" value={selection.matchmaker.languages} accentColor={colors.accentPlum} />
        </ResponsiveGrid>
      )}
    </FormCard>
  );
}
