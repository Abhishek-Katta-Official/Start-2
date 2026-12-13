import { StyleSheet, Text, View } from 'react-native';
import { colors, radius, shadows, spacing, typography } from '@matrimony/config';
import type { ChangeTimelineProps } from '../../types/ChangeTimelineProps';

export function ChangeTimeline({ title, items, emptyMessage = 'No changes yet.' }: ChangeTimelineProps) {
  return (
    <View style={styles.panel}>
      <Text accessibilityRole="header" style={styles.title}>{title}</Text>
      {items.length === 0 && <Text style={styles.detail}>{emptyMessage}</Text>}
      {items.map((item) => (
        <View key={item.key} style={styles.entry}>
          <View style={styles.dot} />
          <View style={styles.body}>
            <Text style={styles.what}>{item.title}</Text>
            {item.detail && <Text style={styles.detail}>{item.detail}</Text>}
            <Text style={styles.meta}>{item.meta}</Text>
          </View>
        </View>
      ))}
    </View>
  );
}

const styles = StyleSheet.create({
  panel: { backgroundColor: colors.surface, borderRadius: radius.md, padding: spacing.lg, gap: spacing.md, ...shadows.card },
  title: { ...typography.title, color: colors.primaryDark },
  entry: { flexDirection: 'row', gap: spacing.md },
  dot: { width: 10, height: 10, borderRadius: 5, marginTop: 6, backgroundColor: colors.gold },
  body: { flex: 1, gap: spacing.xxs },
  what: { ...typography.bodyStrong, color: colors.text },
  detail: { ...typography.body, color: colors.mutedText },
  meta: { ...typography.caption, color: colors.mutedText },
});
