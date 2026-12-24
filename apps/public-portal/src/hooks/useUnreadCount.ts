import { useQuery } from '@tanstack/react-query';
import { notificationKeys, notificationsApi, useRealtimeAwareInterval } from '@matrimony/api-client';

export function useUnreadCount(isEnabled: boolean): number {
  const refetchInterval = useRealtimeAwareInterval(60_000);
  const unread = useQuery({ queryKey: notificationKeys.unreadCount(), queryFn: notificationsApi.countUnread, enabled: isEnabled, refetchInterval });
  return (isEnabled ? unread.data?.unreadCount : null) ?? 0;
}
