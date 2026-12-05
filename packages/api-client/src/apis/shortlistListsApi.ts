import { apiUrl } from '../apiUrl';
import { toQueryString } from '../request/toQueryString';
import { requestJson } from '../requestJson';
import type { ShortlistActivity } from '../types/ShortlistActivity';
import type { ShortlistComparison } from '../types/ShortlistComparison';
import type { ShortlistItem } from '../types/ShortlistItem';
import type { ShortlistItemQuery } from '../types/ShortlistItemQuery';
import type { ShortlistItemRequest } from '../types/ShortlistItemRequest';
import type { ShortlistItems } from '../types/ShortlistItems';
import type { ShortlistItemUpdateRequest } from '../types/ShortlistItemUpdateRequest';
import type { ShortlistListRequest } from '../types/ShortlistListRequest';
import type { ShortlistNote } from '../types/ShortlistNote';
import type { ShortlistReminder } from '../types/ShortlistReminder';
import type { ShortlistReminderRequest } from '../types/ShortlistReminderRequest';
import type { ShortlistSummary } from '../types/ShortlistSummary';
import type { ShortlistTag } from '../types/ShortlistTag';
import type { ShortlistTagRequest } from '../types/ShortlistTagRequest';

const listsUrl = (path = '') => apiUrl(`shortlists/lists${path}`);
const send = <TResponse>(path: string, method: string, body?: unknown) =>
  requestJson<TResponse>(listsUrl(path), { method, body: body === undefined ? undefined : JSON.stringify(body) });

export const shortlistListsApi = {
  list: () => requestJson<ShortlistSummary[]>(listsUrl()),
  read: (shortlistId: string) => requestJson<ShortlistSummary>(listsUrl(`/${shortlistId}`)),
  create: (body: ShortlistListRequest) => send<ShortlistSummary>('', 'POST', body),
  update: (shortlistId: string, body: ShortlistListRequest) => send<ShortlistSummary>(`/${shortlistId}`, 'PUT', body),
  archive: (shortlistId: string) => send<ShortlistSummary>(`/${shortlistId}/archive`, 'POST'),
  restore: (shortlistId: string) => send<ShortlistSummary>(`/${shortlistId}/restore`, 'POST'),
  remove: (shortlistId: string) => send<null>(`/${shortlistId}`, 'DELETE'),
  reorder: (ids: string[]) => send<ShortlistSummary[]>('/reorder', 'PUT', { ids }),
  listItems: (shortlistId: string, query: ShortlistItemQuery = {}) =>
    requestJson<ShortlistItems>(listsUrl(`/${shortlistId}/items?${toQueryString(query)}`)),
  addItem: (shortlistId: string, body: ShortlistItemRequest) => send<ShortlistItem>(`/${shortlistId}/items`, 'POST', body),
  readItem: (itemId: string) => requestJson<ShortlistItem>(listsUrl(`/items/${itemId}`)),
  updateItem: (itemId: string, body: ShortlistItemUpdateRequest) => send<ShortlistItem>(`/items/${itemId}`, 'PUT', body),
  removeItem: (itemId: string) => send<null>(`/items/${itemId}`, 'DELETE'),
  listActivity: (itemId: string) => requestJson<ShortlistActivity[]>(listsUrl(`/items/${itemId}/activity`)),
  listNotes: (itemId: string) => requestJson<ShortlistNote[]>(listsUrl(`/items/${itemId}/notes`)),
  createNote: (itemId: string, text: string) => send<ShortlistNote>(`/items/${itemId}/notes`, 'POST', { text }),
  updateNote: (noteId: string, text: string) => send<ShortlistNote>(`/notes/${noteId}`, 'PUT', { text }),
  removeNote: (noteId: string) => send<null>(`/notes/${noteId}`, 'DELETE'),
  listTags: () => requestJson<ShortlistTag[]>(listsUrl('/tags')),
  createTag: (body: ShortlistTagRequest) => send<ShortlistTag>('/tags', 'POST', body),
  updateTag: (tagId: string, body: ShortlistTagRequest) => send<ShortlistTag>(`/tags/${tagId}`, 'PUT', body),
  removeTag: (tagId: string) => send<null>(`/tags/${tagId}`, 'DELETE'),
  assignTag: (itemId: string, tagId: string) => send<ShortlistItem>(`/items/${itemId}/tags/${tagId}`, 'POST'),
  unassignTag: (itemId: string, tagId: string) => send<ShortlistItem>(`/items/${itemId}/tags/${tagId}`, 'DELETE'),
  listReminders: (includeClosed = false) => requestJson<ShortlistReminder[]>(listsUrl(`/reminders?includeClosed=${includeClosed}`)),
  createReminder: (itemId: string, body: ShortlistReminderRequest) => send<ShortlistReminder>(`/items/${itemId}/reminders`, 'POST', body),
  updateReminder: (reminderId: string, body: ShortlistReminderRequest) => send<ShortlistReminder>(`/reminders/${reminderId}`, 'PUT', body),
  completeReminder: (reminderId: string) => send<ShortlistReminder>(`/reminders/${reminderId}/complete`, 'POST'),
  dismissReminder: (reminderId: string) => send<ShortlistReminder>(`/reminders/${reminderId}/dismiss`, 'POST'),
  cancelReminder: (reminderId: string) => send<null>(`/reminders/${reminderId}`, 'DELETE'),
  compare: (shortlistItemIds: readonly string[]) => send<ShortlistComparison>('/compare', 'POST', { shortlistItemIds }),
};
