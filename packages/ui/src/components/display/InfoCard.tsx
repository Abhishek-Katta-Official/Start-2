import { StyleSheet, Text, View } from 'react-native';
import { colors, radius, shadows, spacing, typography } from '@matrimony/config';
import type { InfoCardProps } from '../../types/InfoCardProps';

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
    borderWidth: 1,
    borderColor: colors.border,
    padding: spacing.lg,
    gap: spacing.sm,
    ...shadows.card,
  },
  accent: { width: 10, height: 10, transform: [{ rotate: '45deg' }] },
  title: { ...typography.title, color: colors.primaryDark },
  value: { ...typography.displayMedium, color: colors.primary },
  description: { ...typography.body, color: colors.mutedText },
});
