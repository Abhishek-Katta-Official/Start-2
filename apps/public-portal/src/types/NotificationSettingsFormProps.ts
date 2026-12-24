import type { NotificationPreferences, NotificationPreferencesRequest } from '@matrimony/api-client';

export interface NotificationSettingsFormProps {
  preferences: NotificationPreferences;
  isSaving: boolean;
  onSave: (request: NotificationPreferencesRequest) => void;
}
