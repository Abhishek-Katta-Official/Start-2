import { StyleSheet, Text, View } from 'react-native';
import { colors, radius, shadows, spacing, typography } from '@matrimony/config';
import type { SettingsPanelProps } from '../../types/SettingsPanelProps';

export function SettingsPanel({ title, subtitle, rows, footer }: SettingsPanelProps) {
  return (
    <View style={styles.panel}>
      <View style={styles.heading}>
        <Text accessibilityRole="header" style={styles.title}>{title}</Text>
        {subtitle && <Text style={styles.caption}>{subtitle}</Text>}
      </View>
      {rows.map((row) => (
        <View key={row.label} style={[styles.row, row.isStacked && styles.rowStacked]}>
          <View style={[styles.copy, row.isStacked && styles.copyStacked]}>
            <Text style={styles.label}>{row.label}</Text>
            {row.description && <Text style={styles.caption}>{row.description}</Text>}
          </View>
          {row.control}
        </View>
      ))}
      {footer && <View style={styles.footer}>{footer}</View>}
    </View>
  );
}

const styles = StyleSheet.create({
  panel: { backgroundColor: colors.surface, borderRadius: radius.md, ...shadows.card },
  heading: { gap: spacing.xxs, paddingHorizontal: spacing.lg, paddingVertical: spacing.md },
  title: { ...typography.title, color: colors.primaryDark },
  row: { flexDirection: 'row', alignItems: 'center', flexWrap: 'wrap', gap: spacing.md, paddingHorizontal: spacing.lg, paddingVertical: spacing.md, borderTopWidth: 1, borderTopColor: colors.border },
  rowStacked: { flexDirection: 'column', alignItems: 'stretch', flexWrap: 'nowrap' },
  copy: { flex: 1, minWidth: 180, gap: spacing.xxs },
  copyStacked: { flexGrow: 0, flexShrink: 0, flexBasis: 'auto', minWidth: 0 },
  label: { ...typography.bodyStrong, color: colors.text },
  caption: { ...typography.caption, color: colors.mutedText },
  footer: { paddingHorizontal: spacing.lg, paddingVertical: spacing.md, borderTopWidth: 1, borderTopColor: colors.border },
});
