import { ApiError } from '@matrimony/api-client';

export const isPrivacyConflict = (error: unknown) => error instanceof ApiError && error.code === 'privacy_safety.conflict';
