import type { NotificationPreference } from '@matrimony/api-client';

export const toPreferenceKey = ({ category, channel }: Pick<NotificationPreference, 'category' | 'channel'>) => `${category}:${channel}`;
