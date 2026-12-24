import { Pressable, StyleSheet, Text, View } from 'react-native';
import { colors, radius, spacing, typography } from '@matrimony/config';
import type { NotificationItemCardProps } from '../../types/NotificationItemCardProps';
import { OverflowMenu } from '../actions/OverflowMenu';
import { StatusBadge } from '../feedback/StatusBadge';

export function NotificationItemCard({ title, body, time, isUnread, countLabel, openLabel, actions, onOpen }: NotificationItemCardProps) {
  return (
    <View style={[styles.card, isUnread && styles.unread]}>
      <Pressable accessibilityRole="button" onPress={onOpen} style={({ pressed }) => [styles.row, pressed && styles.pressed]}>
        <Text style={isUnread ? styles.titleUnread : styles.title}>{title}</Text>
        {(isUnread || countLabel) && (
          <View style={styles.badges}>
            {isUnread && <Text style={styles.unreadLabel}>Unread</Text>}
            {countLabel && <StatusBadge label={countLabel} tone="premium" />}
          </View>
        )}
        <Text style={styles.body}>{body}</Text>
        <View style={styles.footer}>
          <Text style={styles.time}>{time}</Text>
          {openLabel && <Text style={styles.open}>{openLabel}</Text>}
        </View>
      </Pressable>
      <OverflowMenu actions={actions} title={title} />
    </View>
  );
}

const styles = StyleSheet.create({
  card: { flexDirection: 'row', alignItems: 'flex-start', gap: spacing.sm, padding: spacing.md, borderRadius: radius.md, borderWidth: 1, borderColor: colors.border, backgroundColor: colors.surface },
  unread: { borderLeftWidth: 4, paddingLeft: spacing.md - 3, borderLeftColor: colors.gold },
  row: { flex: 1, minHeight: 44, gap: spacing.xs, borderRadius: radius.sm },
  pressed: { backgroundColor: colors.surfaceMuted },
  title: { ...typography.body, color: colors.text },
  titleUnread: { ...typography.bodyStrong, color: colors.text },
  badges: { flexDirection: 'row', flexWrap: 'wrap', alignItems: 'center', gap: spacing.xs },
  unreadLabel: { ...typography.label, color: colors.gold },
  body: { ...typography.body, color: colors.mutedText },
  footer: { flexDirection: 'row', flexWrap: 'wrap', gap: spacing.md },
  time: { ...typography.label, color: colors.mutedText },
  open: { ...typography.label, color: colors.primary },
});
