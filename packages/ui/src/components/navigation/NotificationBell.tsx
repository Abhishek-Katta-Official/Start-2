import { Pressable, StyleSheet, Text, View } from 'react-native';
import { colors, radius, typography } from '@matrimony/config';
import { describeUnreadBadge } from '../../helpers/describeUnreadBadge';
import { useThrottledText } from '../../hooks/useThrottledText';
import type { NotificationBellProps } from '../../types/NotificationBellProps';
import { BellIcon } from './BellIcon';

const announcementInterval = 10_000;

export function NotificationBell({ unreadCount, onPress }: NotificationBellProps) {
  const summary = unreadCount > 0 ? `Notifications, ${unreadCount} unread` : 'Notifications';
  const announcement = useThrottledText(unreadCount > 0 ? summary : '', announcementInterval);
  return (
    <View>
      <Pressable accessibilityRole="button" accessibilityLabel={summary} onPress={onPress} style={({ pressed }) => [styles.bell, pressed && styles.pressed]}>
        <BellIcon />
        {unreadCount > 0 && (
          <View style={styles.badge}>
            <Text style={styles.count}>{describeUnreadBadge(unreadCount)}</Text>
          </View>
        )}
      </Pressable>
      <Text accessibilityLiveRegion="polite" style={styles.announcement}>{announcement}</Text>
    </View>
  );
}

const styles = StyleSheet.create({
  bell: { width: 44, height: 44, alignItems: 'center', justifyContent: 'center', borderRadius: radius.pill, borderWidth: 1, borderColor: colors.border, backgroundColor: colors.surface },
  pressed: { backgroundColor: colors.surfaceMuted },
  badge: { position: 'absolute', top: -4, right: -4, minWidth: 20, height: 20, paddingHorizontal: 5, alignItems: 'center', justifyContent: 'center', borderRadius: radius.pill, backgroundColor: colors.primary },
  count: { ...typography.label, fontSize: 11, lineHeight: 14, color: colors.onPrimary },
  announcement: { position: 'absolute', width: 1, height: 1, overflow: 'hidden', opacity: 0 },
});
