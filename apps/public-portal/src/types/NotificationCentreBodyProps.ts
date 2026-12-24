import type { useNotificationCentre } from '../hooks/useNotificationCentre';

export interface NotificationCentreBodyProps {
  centre: ReturnType<typeof useNotificationCentre>;
}
