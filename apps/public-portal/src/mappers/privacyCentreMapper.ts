import type { PrivacyPreferences, PrivacyPreferencesRequest } from '@matrimony/api-client';
import { audienceLabels } from '../constants/audienceLabels';
import { discoverabilityLabels } from '../constants/discoverabilityLabels';
import { toPrivacyValue } from '../helpers/toPrivacyValue';
import type { PrivacyFormValues } from '../types/forms/PrivacyFormValues';

export const mapPrivacyForm = (preferences: PrivacyPreferences): PrivacyFormValues => ({
  discoverability: discoverabilityLabels[preferences.profileDiscoverability],
  photo: audienceLabels[preferences.photoVisibility],
  contact: audienceLabels[preferences.contactVisibility],
  onlineStatus: audienceLabels[preferences.onlineStatusVisibility],
  lastSeen: audienceLabels[preferences.lastSeenVisibility],
});

export const mapPrivacyRequest = (values: PrivacyFormValues, expectedVersion: number): PrivacyPreferencesRequest => ({
  profileDiscoverability: toPrivacyValue(discoverabilityLabels, values.discoverability),
  photoVisibility: toPrivacyValue(audienceLabels, values.photo),
  contactVisibility: toPrivacyValue(audienceLabels, values.contact),
  onlineStatusVisibility: toPrivacyValue(audienceLabels, values.onlineStatus),
  lastSeenVisibility: toPrivacyValue(audienceLabels, values.lastSeen),
  expectedVersion,
});
