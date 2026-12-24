import { Notice } from '@matrimony/ui';
import type { NotificationCentreBodyProps } from '../../types/NotificationCentreBodyProps';
import { NotificationList } from './NotificationList';
import { NotificationLoadError } from './NotificationLoadError';
import { NotificationSkeleton } from './NotificationSkeleton';

export function NotificationCentreBody({ centre }: NotificationCentreBodyProps) {
  const { list, views, changes, category } = centre;
  return list.isPending ? (
    <NotificationSkeleton label="Loading notifications" rowCount={5} />
  ) : !list.data ? (
    <NotificationLoadError title="Couldn't load notifications. Try again." onRetry={() => list.refetch()} />
  ) : views.length === 0 ? (
    <Notice tone="info" title={category ? 'Nothing in this category yet.' : "You're all caught up. New interests, messages and updates appear here."} />
  ) : (
    <NotificationList views={views} changes={changes} hasMore={list.hasNextPage} isLoadingMore={list.isFetchingNextPage} onLoadMore={() => list.fetchNextPage()} />
  );
}
