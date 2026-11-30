import { StyleSheet, Text, View } from 'react-native';
import { colors, radius, shadows, spacing, typography } from '@matrimony/config';
import type { InfoCardProps } from '../types/InfoCardProps';

export function InfoCard({ title, value, description, accentColor = colors.gold }: InfoCardProps) {
  return (
    <View style={styles.card}>
      <View style={[styles.accent, { backgroundColor: accentColor }]} />
      <Text style={styles.title}>{title}</Text>
      {value !== undefined && <Text style={styles.value}>{value}</Text>}
      {description && <Text style={styles.description}>{description}</Text>}
    </View>
  );
}

const styles = StyleSheet.create({
  card: {
    flex: 1,
    backgroundColor: colors.surface,
    borderRadius: radius.md,
    padding: spacing.lg,
    gap: spacing.sm,
    ...shadows.card,
  },
  accent: { width: 40, height: 4, borderRadius: 2 },
  title: { ...typography.overline, color: colors.mutedText },
  value: { ...typography.displayMedium, color: colors.primary },
  description: { ...typography.body, color: colors.mutedText },
});
