import { ApiError } from '@matrimony/api-client';

export const isNotificationConflict = (error: unknown) => error instanceof ApiError && error.code === 'notification.concurrent_change';
