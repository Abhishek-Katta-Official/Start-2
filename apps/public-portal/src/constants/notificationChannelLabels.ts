import type { NotificationChannel } from '@matrimony/api-client';

export const notificationChannelLabels: Record<NotificationChannel, string> = {
  InApp: 'In the app',
  Email: 'Email',
  Sms: 'Text message',
  WhatsApp: 'WhatsApp',
  Push: 'Push alert',
};
