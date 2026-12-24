import { StyleSheet, View } from 'react-native';
import { spacing } from '@matrimony/config';
import { PremiumButton } from '@matrimony/ui';
import type { NotificationListProps } from '../../types/NotificationListProps';
import { NotificationItemRow } from './NotificationItemRow';

export function NotificationList({ views, changes, hasMore, isLoadingMore, onLoadMore }: NotificationListProps) {
  return (
    <View style={styles.list}>
      {views.map((view) => (
        <NotificationItemRow key={view.id} view={view} changes={changes} />
      ))}
      {hasMore && <PremiumButton label={isLoadingMore ? 'Loading more' : 'Show older'} variant="secondary" isDisabled={isLoadingMore} onPress={onLoadMore} />}
    </View>
  );
}

const styles = StyleSheet.create({ list: { gap: spacing.sm } });
