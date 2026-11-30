import { ApiError } from './ApiError';

export function nullWhenNotFound(error: unknown): null {
  if (error instanceof ApiError && error.status === 404) {
    return null;
  }

  throw error;
}
