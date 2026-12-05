export interface ShortlistReminderRequest {
  reminderType: string | null;
  title: string;
  description: string | null;
  remindAt: string;
  timeZoneId: string | null;
}
