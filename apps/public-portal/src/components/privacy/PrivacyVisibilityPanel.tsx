import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { usePrivacyPreferences } from '../../hooks/usePrivacyPreferences';
import { PrivacyExplanation } from './PrivacyExplanation';
import { PrivacyLoadError } from './PrivacyLoadError';
import { PrivacySaveNotices } from './PrivacySaveNotices';
import { PrivacyVisibilityForm } from './PrivacyVisibilityForm';
import { PrivacyVisibilityLayout } from './PrivacyVisibilityLayout';

export function PrivacyVisibilityPanel() {
  const { preferences, save, isConflict } = usePrivacyPreferences();
  return preferences.isPending ? (
    <ActivityIndicator color={colors.primary} accessibilityLabel="Loading privacy settings" />
  ) : !preferences.data ? (
    <PrivacyLoadError error={preferences.error} onRetry={() => preferences.refetch()} />
  ) : (
    <PrivacyVisibilityLayout explanation={<PrivacyExplanation />}>
      <PrivacySaveNotices isSaved={save.isSuccess} isConflict={isConflict} error={save.error} />
      <PrivacyVisibilityForm key={preferences.data.version} preferences={preferences.data} isSaving={save.isPending} onSave={save.mutate} />
    </PrivacyVisibilityLayout>
  );
}
