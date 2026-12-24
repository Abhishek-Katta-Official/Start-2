import { useInfiniteQuery } from '@tanstack/react-query';
import { notificationKeys, notificationsApi, useRealtimeAwareInterval, type NotificationCategory, type NotificationPage } from '@matrimony/api-client';

export function useNotificationList(category: NotificationCategory | null) {
  const refetchInterval = useRealtimeAwareInterval(60_000);
  return useInfiniteQuery({
    queryKey: notificationKeys.mine({ category }),
    queryFn: ({ pageParam }) => notificationsApi.listMine({ category, before: pageParam }),
    initialPageParam: null as string | null,
    getNextPageParam: (page: NotificationPage) => page.nextCursor,
    refetchInterval,
  });
}
