import type { ShortlistListRequest, ShortlistReminderRequest } from '@matrimony/api-client';
import { firstOrNull } from '../helpers/firstOrNull';
import type { ShortlistListFormValues } from '../types/forms/ShortlistListFormValues';
import type { ShortlistReminderFormValues } from '../types/forms/ShortlistReminderFormValues';

export const emptyShortlistListForm: ShortlistListFormValues = { name: '', description: '' };

export const emptyShortlistReminderForm: ShortlistReminderFormValues = { title: '', remindOn: '', reminderType: ['Review'] };

export const mapShortlistListRequest = (values: ShortlistListFormValues): ShortlistListRequest => ({
  name: values.name.trim(),
  description: values.description.trim() || null,
});

export const mapShortlistReminderRequest = (values: ShortlistReminderFormValues): ShortlistReminderRequest => ({
  reminderType: firstOrNull(values.reminderType),
  title: values.title.trim(),
  description: null,
  remindAt: new Date(values.remindOn.trim().replace(' ', 'T')).toISOString(),
  timeZoneId: Intl.DateTimeFormat().resolvedOptions().timeZone ?? null,
});
