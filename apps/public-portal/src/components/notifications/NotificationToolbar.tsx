import { router, type Href } from 'expo-router';
import { StyleSheet, Text, View } from 'react-native';
import { colors, spacing, typography } from '@matrimony/config';
import { PremiumButton, SelectField } from '@matrimony/ui';
import { mapFilterCategory, mapFilterLabel, notificationFilterOptions } from '../../mappers/notificationCategoryFilterMapper';
import type { NotificationToolbarProps } from '../../types/NotificationToolbarProps';

export function NotificationToolbar({ category, unreadCount, isMarkingAll, onChangeCategory, onMarkAllRead }: NotificationToolbarProps) {
  return (
    <View style={styles.toolbar}>
      <Text style={styles.count}>{unreadCount > 0 ? `${unreadCount} unread` : 'Nothing unread'}</Text>
      <SelectField label="Category" options={notificationFilterOptions} selected={[mapFilterLabel(category)]} onChange={([label]) => onChangeCategory(mapFilterCategory(label))} />
      <View style={styles.actions}>
        <PremiumButton label="Mark all read" variant="secondary" isDisabled={unreadCount === 0 || isMarkingAll} onPress={onMarkAllRead} />
        <PremiumButton label="Settings" variant="secondary" accessibilityLabel="Notification settings" onPress={() => router.push('/notifications/preferences' as Href)} />
      </View>
    </View>
  );
}

const styles = StyleSheet.create({
  toolbar: { gap: spacing.sm },
  count: { ...typography.title, color: colors.text },
  actions: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.sm },
});
