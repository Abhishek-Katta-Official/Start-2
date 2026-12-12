import { ApiError } from '@matrimony/api-client';

export const rejectWithCode = (caught: unknown, remember: (code: string | null) => void): Promise<never> => {
  remember(caught instanceof ApiError ? caught.code : null);
  return Promise.reject(caught);
};
