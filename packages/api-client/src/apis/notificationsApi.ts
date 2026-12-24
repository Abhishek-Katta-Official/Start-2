import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { NotificationPreferences } from '../types/NotificationPreferences';
import type { NotificationPreferencesRequest } from '../types/NotificationPreferencesRequest';

const notificationsUrl = (path: string) => apiUrl(`notifications${path}`);
const send = (method: string, body?: object) => ({ method, body: body ? JSON.stringify(body) : undefined });

export const notificationsApi = {
  readPreferences: () => requestJson<NotificationPreferences>(notificationsUrl('/preferences')),
  updatePreferences: (request: NotificationPreferencesRequest) => requestJson<NotificationPreferences>(notificationsUrl('/preferences'), send('PUT', request)),
};
