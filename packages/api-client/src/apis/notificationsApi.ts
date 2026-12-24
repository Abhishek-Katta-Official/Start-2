import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { NotificationItem } from '../types/NotificationItem';
import type { NotificationListFilter } from '../types/NotificationListFilter';
import type { NotificationPage } from '../types/NotificationPage';
import type { NotificationPreferences } from '../types/NotificationPreferences';
import type { NotificationPreferencesRequest } from '../types/NotificationPreferencesRequest';
import type { NotificationReadAllRequest } from '../types/NotificationReadAllRequest';
import type { NotificationUnreadCount } from '../types/NotificationUnreadCount';
import { notificationListPath } from './notificationListPath';

const notificationsUrl = (path: string) => apiUrl(`notifications${path}`);
const send = (method: string, body?: object) => ({ method, body: body ? JSON.stringify(body) : undefined });

export const notificationsApi = {
  listMine: (filter: NotificationListFilter = {}) => requestJson<NotificationPage>(notificationsUrl(notificationListPath(filter))),
  countUnread: () => requestJson<NotificationUnreadCount>(notificationsUrl('/mine/unread-count')),
  find: (notificationId: string) => requestJson<NotificationItem>(notificationsUrl(`/${notificationId}`)),
  markRead: (notificationId: string) => requestJson<NotificationUnreadCount>(notificationsUrl(`/${notificationId}/read`), send('POST')),
  markAllRead: (request: NotificationReadAllRequest = {}) => requestJson<NotificationUnreadCount>(notificationsUrl('/read-all'), send('POST', request)),
  dismiss: (notificationId: string) => requestJson<NotificationUnreadCount>(notificationsUrl(`/${notificationId}/dismiss`), send('POST')),
  readPreferences: () => requestJson<NotificationPreferences>(notificationsUrl('/preferences')),
  updatePreferences: (request: NotificationPreferencesRequest) => requestJson<NotificationPreferences>(notificationsUrl('/preferences'), send('PUT', request)),
};
