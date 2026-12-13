import { Pressable, StyleSheet, Text, View } from 'react-native';
import { colors, radius, shadows, spacing, typography } from '@matrimony/config';
import type { SegmentedTabsProps } from '../../types/SegmentedTabsProps';

export function SegmentedTabs({ tabs, active, onChange }: SegmentedTabsProps) {
  return (
    <View accessibilityRole="tablist" style={styles.bar}>
      {tabs.map((tab) => (
        <Pressable
          key={tab}
          accessibilityRole="tab"
          accessibilityState={{ selected: tab === active }}
          onPress={() => onChange(tab)}
          style={[styles.tab, tab === active && styles.tabActive]}
        >
          <Text style={[styles.label, tab === active && styles.labelActive]}>{tab}</Text>
        </Pressable>
      ))}
    </View>
  );
}

const styles = StyleSheet.create({
  bar: {
    flexDirection: 'row',
    flexWrap: 'wrap',
    alignSelf: 'flex-start',
    gap: spacing.xs,
    padding: spacing.xxs,
    borderRadius: radius.md,
    backgroundColor: colors.surfaceMuted,
  },
  tab: { paddingHorizontal: spacing.md, paddingVertical: spacing.xs + 2, borderRadius: radius.sm },
  tabActive: { backgroundColor: colors.surface, ...shadows.card },
  label: { ...typography.body, color: colors.mutedText },
  labelActive: { ...typography.bodyStrong, color: colors.primary },
});
