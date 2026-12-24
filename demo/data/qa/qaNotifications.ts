import type { QaPerson } from './qaPeople';
import { okApi } from './rawApi';

export interface QaNotification {
  id: string;
  typeCode: string;
  category: string;
  title: string;
  deepLink: string | null;
  groupCount: number;
  isRead: boolean;
}

export async function listNotifications(person: QaPerson) {
  return (await okApi<{ items: QaNotification[] }>('notifications/mine?limit=50', { token: await person.token() })).items;
}

export async function listByType(person: QaPerson, typeCode: string) {
  return (await listNotifications(person)).filter((item) => item.typeCode === typeCode);
}

export async function clearNotifications(person: QaPerson) {
  await okApi('notifications/read-all', { method: 'POST', token: await person.token(), body: {} });
}

export async function countUnread(person: QaPerson) {
  return (await okApi<{ unreadCount: number }>('notifications/mine/unread-count', { token: await person.token() })).unreadCount;
}
