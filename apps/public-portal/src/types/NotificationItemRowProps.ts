import type { NotificationChanges } from './NotificationChanges';
import type { NotificationItemView } from './NotificationItemView';

export interface NotificationItemRowProps {
  view: NotificationItemView;
  changes: NotificationChanges;
}
