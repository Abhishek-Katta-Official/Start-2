import { useState } from 'react';
import { router } from 'expo-router';
import type { NotificationPreferences } from '@matrimony/api-client';
import { isNotificationFormChanged } from '../helpers/isNotificationFormChanged';
import { mapDefaultPreferencesForm, mapPreferencesForm } from '../mappers/notificationPreferencesMapper';

export function useNotificationSettingsForm(preferences: NotificationPreferences) {
  const [values, setValues] = useState(() => mapPreferencesForm(preferences));
  const toggle = (choiceKey: string, isOn: boolean) => setValues((current) => ({ ...current, choices: { ...current.choices, [choiceKey]: isOn } }));
  const moreActions = [
    { label: 'Reset to defaults', onPress: () => setValues(mapDefaultPreferencesForm(preferences)) },
    { label: 'Manage consents', onPress: () => router.push('/privacy') },
  ];
  return { values, toggle, moreActions, isChanged: isNotificationFormChanged(values, mapPreferencesForm(preferences)) };
}
