import { NotificationPreferencesPanel } from '@matrimony/ui';
import { useNotificationSettingsForm } from '../../hooks/useNotificationSettingsForm';
import { mapPreferenceCategories, mapPreferencesRequest } from '../../mappers/notificationPreferencesMapper';
import type { NotificationSettingsFormProps } from '../../types/NotificationSettingsFormProps';

export function NotificationSettingsForm({ preferences, isSaving, onSave }: NotificationSettingsFormProps) {
  const form = useNotificationSettingsForm(preferences);
  return (
    <NotificationPreferencesPanel
      categories={mapPreferenceCategories(preferences, form.values)}
      onToggle={form.toggle}
      isChanged={form.isChanged}
      isSaving={isSaving}
      onSave={() => onSave(mapPreferencesRequest(preferences, form.values))}
      moreActions={form.moreActions}
    />
  );
}
