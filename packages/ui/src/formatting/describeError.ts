import { ApiError } from '@matrimony/api-client';

export function describeError(error: unknown): string | null {
  if (!error) return null;
  if (error instanceof ApiError || error instanceof Error) return error.message;
  return 'Something went wrong. Check that the API is running.';
}
