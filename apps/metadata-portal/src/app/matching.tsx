import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { Notice, ScreenContainer, describeError } from '@matrimony/ui';
import { ScoringSettingsForm } from '../components/matching/ScoringSettingsForm';
import { RequirePlatformAdmin } from '../components/RequirePlatformAdmin';
import { useScoringSettings } from '../hooks/useScoringSettings';

function ScoringSettings() {
  const settings = useScoringSettings();
  return settings.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : settings.error ? (
    <Notice tone="danger" title={describeError(settings.error) ?? 'Could not load the matching settings.'} />
  ) : (
    <ScoringSettingsForm settings={settings.data} />
  );
}

export default function MatchingSettingsScreen() {
  return (
    <ScreenContainer overline="Phase 3 · Match engine" title="Matching" subtitle="Scoring weights and rules used to rank daily recommendations.">
      <RequirePlatformAdmin>
        <ScoringSettings />
      </RequirePlatformAdmin>
    </ScreenContainer>
  );
}
