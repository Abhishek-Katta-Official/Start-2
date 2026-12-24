import type { NotificationChanges } from './NotificationChanges';
import type { NotificationItemView } from './NotificationItemView';

export interface NotificationListProps {
  views: readonly NotificationItemView[];
  changes: NotificationChanges;
  hasMore: boolean;
  isLoadingMore: boolean;
  onLoadMore: () => void;
}
