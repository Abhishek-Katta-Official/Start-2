import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { Notice, ScreenContainer, describeError } from '@matrimony/ui';
import { EngagementSettingsForm } from '../components/engagement/EngagementSettingsForm';
import { RequirePlatformAdmin } from '../components/RequirePlatformAdmin';
import { useEngagementSettings } from '../hooks/useEngagementSettings';

function EngagementSettings() {
  const settings = useEngagementSettings();
  return settings.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : settings.error || !settings.interest || !settings.shortlist ? (
    <Notice tone="danger" title={describeError(settings.error) ?? 'Could not load the engagement settings.'} />
  ) : (
    <EngagementSettingsForm interest={settings.interest} shortlist={settings.shortlist} />
  );
}

export default function EngagementSettingsScreen() {
  return (
    <ScreenContainer overline="Phase 4 · Engagement" title="Engagement" subtitle="Interest expiry, cooling-off and daily limits, and shortlist sizes for free and paid members.">
      <RequirePlatformAdmin>
        <EngagementSettings />
      </RequirePlatformAdmin>
    </ScreenContainer>
  );
}
