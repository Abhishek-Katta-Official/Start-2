import { ApiError, preferencesApi, type PartnerPreference } from '@matrimony/api-client';

const keepDraftWhenIncomplete = (error: unknown) => {
  if (error instanceof ApiError && error.code === 'preferences.cannot_activate') return preferencesApi.readMine();
  throw error;
};

export const saveAndActivatePreferences = (body: PartnerPreference) =>
  preferencesApi.saveMine(body).then(() => preferencesApi.activateMine().catch(keepDraftWhenIncomplete));
