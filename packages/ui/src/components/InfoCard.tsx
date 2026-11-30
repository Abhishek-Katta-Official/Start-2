import { StyleSheet, Text, View } from 'react-native';
import { colors, layout, spacing } from '@matrimony/config';
import type { InfoCardProps } from '../types/InfoCardProps';

export function InfoCard({ title, value, description, accentColor = colors.blue }: InfoCardProps) {
  return (
    <View style={[styles.card, { borderTopColor: accentColor }]}>
      <Text style={styles.title}>{title}</Text>
      {value !== undefined && <Text style={[styles.value, { color: accentColor }]}>{value}</Text>}
      {description && <Text style={styles.description}>{description}</Text>}
    </View>
  );
}

const styles = StyleSheet.create({
  card: {
    flex: 1,
    backgroundColor: colors.surface,
    borderRadius: layout.cornerRadius,
    borderWidth: StyleSheet.hairlineWidth,
    borderColor: colors.border,
    borderTopWidth: 4,
    padding: spacing.md,
    gap: spacing.xs,
  },
  title: { color: colors.text, fontSize: 16, fontWeight: '700' },
  value: { fontSize: 28, fontWeight: '700' },
  description: { color: colors.mutedText, fontSize: 14 },
});
