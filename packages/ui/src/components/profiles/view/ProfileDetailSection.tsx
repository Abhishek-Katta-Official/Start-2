import { StyleSheet, Text, View } from 'react-native';
import { colors, radius, shadows, spacing, typography } from '@matrimony/config';
import type { ProfileDetailSectionProps } from '../../../types/ProfileDetailSectionProps';
import { OrnamentDivider } from '../../display/OrnamentDivider';

export function ProfileDetailSection({ title, rows }: ProfileDetailSectionProps) {
  return (
    <View style={styles.card}>
      <Text accessibilityRole="header" style={styles.title}>{title}</Text>
      <OrnamentDivider />
      {rows.map((row, index) => (
        <View key={row.key} style={[styles.row, index % 2 === 1 && styles.rowAlternate]}>
          <Text style={styles.label}>{row.label}</Text>
          <Text style={styles.value}>{row.value}</Text>
        </View>
      ))}
    </View>
  );
}

const styles = StyleSheet.create({
  card: { flexGrow: 1, flexBasis: 320, backgroundColor: colors.surface, borderRadius: radius.md, borderWidth: 1, borderColor: colors.border, padding: spacing.lg, gap: spacing.sm, ...shadows.card },
  title: { ...typography.headline, color: colors.primaryDark, textAlign: 'center' },
  row: { flexDirection: 'row', justifyContent: 'space-between', gap: spacing.md, paddingVertical: spacing.xs, paddingHorizontal: spacing.sm, borderRadius: radius.sm },
  rowAlternate: { backgroundColor: colors.background },
  label: { ...typography.label, color: colors.mutedText, flexShrink: 0, maxWidth: '45%' },
  value: { ...typography.bodyStrong, color: colors.text, flexShrink: 1, textAlign: 'right' },
});
