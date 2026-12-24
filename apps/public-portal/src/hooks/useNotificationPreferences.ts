import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { notificationKeys, notificationsApi, type NotificationPreferences } from '@matrimony/api-client';
import { isNotificationConflict } from '../helpers/isNotificationConflict';

export function useNotificationPreferences() {
  const queryClient = useQueryClient();
  const preferences = useQuery({ queryKey: notificationKeys.preferences(), queryFn: notificationsApi.readPreferences });
  const save = useMutation({
    mutationFn: notificationsApi.updatePreferences,
    onSuccess: (saved: NotificationPreferences) => queryClient.setQueryData(notificationKeys.preferences(), saved),
    onError: (error) => isNotificationConflict(error) && queryClient.invalidateQueries({ queryKey: notificationKeys.preferences() }),
  });
  return { preferences, save, isConflict: isNotificationConflict(save.error) };
}
