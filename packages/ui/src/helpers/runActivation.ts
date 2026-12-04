import { ApiError, type PreferenceWorkspaceApi } from '@matrimony/api-client';

export const runActivation = (api: PreferenceWorkspaceApi, confirmExclusions: boolean, onConfirmationNeeded: (fieldCodes: string[] | null) => void) =>
  api.activate(confirmExclusions)
    .then(() => onConfirmationNeeded(null))
    .catch((error: unknown) => {
      if (error instanceof ApiError && error.code === 'preferences.confirmation_required') return onConfirmationNeeded(error.details);
      throw error;
    });
