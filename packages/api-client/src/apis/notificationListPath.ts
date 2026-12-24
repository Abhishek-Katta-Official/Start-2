import type { NotificationListFilter } from '../types/NotificationListFilter';

export const notificationListPath = (filter: NotificationListFilter) => {
  const values = Object.entries(filter).filter(([, value]) => value !== null && value !== undefined);
  const query = new URLSearchParams(values.map(([name, value]) => [name, String(value)])).toString();
  return query ? `/mine?${query}` : '/mine';
};
