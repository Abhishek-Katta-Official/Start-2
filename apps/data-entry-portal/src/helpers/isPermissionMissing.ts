import { ApiError } from '@matrimony/api-client';

export const isPermissionMissing = (error: unknown) => error instanceof ApiError && error.code === 'matchmaker.permission_missing';
