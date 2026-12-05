export interface ShortlistReminder {
  id: string;
  shortlistItemId: string;
  shortlistId: string;
  reminderType: string;
  title: string;
  description: string | null;
  remindAt: string;
  timeZoneId: string;
  status: string;
  sentOn: string | null;
  closedOn: string | null;
}
