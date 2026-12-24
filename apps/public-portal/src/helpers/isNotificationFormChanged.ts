import type { NotificationPreferencesForm } from '../types/forms/NotificationPreferencesForm';

export const isNotificationFormChanged = (values: NotificationPreferencesForm, saved: NotificationPreferencesForm) => JSON.stringify(values) !== JSON.stringify(saved);
