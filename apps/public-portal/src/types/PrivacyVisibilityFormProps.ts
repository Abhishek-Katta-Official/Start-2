import type { PrivacyPreferences, PrivacyPreferencesRequest } from '@matrimony/api-client';

export interface PrivacyVisibilityFormProps {
  preferences: PrivacyPreferences;
  isSaving: boolean;
  onSave: (request: PrivacyPreferencesRequest) => void;
}
