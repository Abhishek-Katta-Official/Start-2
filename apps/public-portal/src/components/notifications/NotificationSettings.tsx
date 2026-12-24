import { useNotificationPreferences } from '../../hooks/useNotificationPreferences';
import { NotificationLoadError } from './NotificationLoadError';
import { NotificationSaveNotices } from './NotificationSaveNotices';
import { NotificationSettingsForm } from './NotificationSettingsForm';
import { NotificationSkeleton } from './NotificationSkeleton';

export function NotificationSettings() {
  const { preferences, save, isConflict } = useNotificationPreferences();
  return preferences.isPending ? (
    <NotificationSkeleton label="Loading notification settings" rowCount={4} />
  ) : !preferences.data ? (
    <NotificationLoadError title="Couldn't load your settings. Try again." onRetry={() => preferences.refetch()} />
  ) : (
    <>
      <NotificationSaveNotices isSaved={save.isSuccess} isConflict={isConflict} error={save.error} />
      <NotificationSettingsForm key={preferences.data.version} preferences={preferences.data} isSaving={save.isPending} onSave={save.mutate} />
    </>
  );
}
