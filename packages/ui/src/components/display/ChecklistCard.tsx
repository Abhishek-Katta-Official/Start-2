import { StyleSheet, Text, View } from 'react-native';
import { colors, radius, shadows, spacing, typography } from '@matrimony/config';
import type { ChecklistCardProps } from '../../types/ChecklistCardProps';

export function ChecklistCard({ title, items }: ChecklistCardProps) {
  return (
    <View style={styles.panel}>
      <Text accessibilityRole="header" style={styles.title}>{title}</Text>
      {items.map((item) => (
        <View key={item.label} style={styles.row}>
          <View style={[styles.dot, { backgroundColor: item.isDone ? colors.success : colors.gold }]} />
          <Text style={styles.label}>{item.label}</Text>
          <Text style={[styles.status, { color: item.isDone ? colors.success : colors.warning }]}>{item.isDone ? 'Done' : 'Pending'}</Text>
        </View>
      ))}
    </View>
  );
}

const styles = StyleSheet.create({
  panel: { backgroundColor: colors.surface, borderRadius: radius.md, padding: spacing.lg, gap: spacing.sm, ...shadows.card },
  title: { ...typography.title, color: colors.primaryDark },
  row: { flexDirection: 'row', alignItems: 'center', gap: spacing.md, paddingVertical: 6 },
  dot: { width: 10, height: 10, borderRadius: 5 },
  label: { ...typography.body, color: colors.text, flex: 1 },
  status: typography.label,
});
