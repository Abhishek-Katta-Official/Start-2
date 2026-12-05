import type { ShortlistItem, ShortlistReminder, ShortlistSummary } from '@matrimony/api-client';
import { countLabel, humanize } from '@matrimony/ui';

export const describeShortlistMeta = (summary: ShortlistSummary): string =>
  [countLabel(summary.candidateCount, 'profile', 'profiles'), summary.isDefault ? 'Default' : null, humanize(summary.status), summary.description]
    .filter(Boolean)
    .join(' · ');

export const describeItemMeta = (item: ShortlistItem): string =>
  item.candidate
    ? [item.candidate.age, item.candidate.city, item.candidate.highestEducation, item.candidate.occupation].filter(Boolean).join(' · ')
    : 'This profile is no longer available.';

export const describeItemLabel = (item: ShortlistItem): string =>
  [
    `${humanize(item.priority)} priority`,
    humanize(item.reviewStatus),
    item.noteCount > 0 ? countLabel(item.noteCount, 'note', 'notes') : null,
    item.openReminderCount > 0 ? countLabel(item.openReminderCount, 'reminder', 'reminders') : null,
    item.isAddedOnBehalf ? 'Added by your matchmaker' : null,
  ]
    .filter(Boolean)
    .join(' · ');

export const describeItemBadges = (item: ShortlistItem): string[] => item.tags.map((tag) => tag.name);

export const describeReminder = (reminder: ShortlistReminder): string =>
  `${humanize(reminder.reminderType)} · ${new Date(reminder.remindAt).toLocaleString()} · ${humanize(reminder.status)}`;
