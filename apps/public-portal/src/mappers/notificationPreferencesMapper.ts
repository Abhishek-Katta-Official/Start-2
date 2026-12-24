import type { NotificationCategory, NotificationPreference, NotificationPreferences, NotificationPreferencesRequest } from '@matrimony/api-client';
import type { NotificationCategoryChoices } from '@matrimony/ui';
import { notificationCategories } from '../constants/notificationCategories';
import { notificationChannelLabels } from '../constants/notificationChannelLabels';
import { toPreferenceKey } from '../helpers/toPreferenceKey';
import type { NotificationPreferencesForm } from '../types/forms/NotificationPreferencesForm';

const mapChoices = (preferences: NotificationPreference[], read: (preference: NotificationPreference) => boolean) =>
  Object.fromEntries(preferences.map((preference) => [toPreferenceKey(preference), read(preference)]));

const mapChannelChoice = (preference: NotificationPreference, form: NotificationPreferencesForm) => ({
  key: toPreferenceKey(preference),
  label: notificationChannelLabels[preference.channel],
  accessibilityLabel: `${notificationCategories[preference.category].title} on ${notificationChannelLabels[preference.channel]}`,
  isOn: form.choices[toPreferenceKey(preference)],
  isLocked: preference.isLocked,
});

export const mapPreferencesForm = (source: NotificationPreferences): NotificationPreferencesForm => ({
  choices: mapChoices(source.preferences, (preference) => preference.isEnabled),
  quietHours: source.quietHours,
});

export const mapDefaultPreferencesForm = (source: NotificationPreferences): NotificationPreferencesForm => ({
  choices: mapChoices(source.preferences, (preference) => preference.isOnByDefault),
  quietHours: source.defaultQuietHours,
});

export const mapPreferenceCategories = (source: NotificationPreferences, form: NotificationPreferencesForm): NotificationCategoryChoices[] =>
  (Object.keys(notificationCategories) as NotificationCategory[]).map((category) => ({
    key: category,
    ...notificationCategories[category],
    choices: source.preferences.filter((preference) => preference.category === category).map((preference) => mapChannelChoice(preference, form)),
  }));

export const mapPreferencesRequest = (source: NotificationPreferences, form: NotificationPreferencesForm): NotificationPreferencesRequest => ({
  expectedVersion: source.version,
  preferences: source.preferences.map((preference) => ({
    category: preference.category,
    channel: preference.channel,
    isEnabled: form.choices[toPreferenceKey(preference)],
  })),
  quietHours: form.quietHours,
});
