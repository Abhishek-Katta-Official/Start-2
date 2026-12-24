import { useQueryClient } from '@tanstack/react-query';
import { notificationKeys, realtimeTopics, useRealtimeTopic } from '@matrimony/api-client';
import { useRealtimeConnected } from './useRealtimeConnected';

export function useNotificationUpdates() {
  const queryClient = useQueryClient();
  const refresh = () => void queryClient.invalidateQueries({ queryKey: notificationKeys.centre() });
  useRealtimeTopic(realtimeTopics.notificationCreated, refresh);
  useRealtimeTopic(realtimeTopics.notificationUnreadChanged, refresh);
  useRealtimeConnected(refresh);
}
