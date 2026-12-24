import { useMutation, useQueryClient } from '@tanstack/react-query';
import { notificationsApi, type NotificationUnreadCount } from '@matrimony/api-client';
import { applyUnreadCount } from '../helpers/applyUnreadCount';

export function useNotificationChanges() {
  const queryClient = useQueryClient();
  const onSuccess = (unread: NotificationUnreadCount) => applyUnreadCount(queryClient, unread);
  const markRead = useMutation({ mutationFn: notificationsApi.markRead, onSuccess });
  const markAllRead = useMutation({ mutationFn: notificationsApi.markAllRead, onSuccess });
  const dismiss = useMutation({ mutationFn: notificationsApi.dismiss, onSuccess });
  return { markRead, markAllRead, dismiss };
}
