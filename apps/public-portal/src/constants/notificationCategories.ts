import type { NotificationCategory } from '@matrimony/api-client';

export const notificationCategories: Record<NotificationCategory, { title: string; description: string }> = {
  Security: { title: 'Security', description: 'Password changes and who can manage your membership. Always on for your safety.' },
  Transactional: { title: 'Membership', description: 'Your membership number, status and other records you need.' },
  Service: { title: 'Updates', description: 'Interests, messages, photo requests, matches and profile reviews.' },
  Marketing: { title: 'Offers and news', description: 'Also needs your consent in Privacy. Use More, then Manage consents.' },
};
