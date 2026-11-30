import { ApiError } from '@matrimony/api-client';

export function describeError(error: unknown): string | null {
  if (!error) {
    return null;
  }
  return error instanceof ApiError ? error.message : 'Something went wrong. Check that the API is running.';
}
