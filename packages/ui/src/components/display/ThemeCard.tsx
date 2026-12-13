import { StyleSheet, Text, View } from 'react-native';
import { colors, radius, shadows, spacing, typography } from '@matrimony/config';
import type { ThemeCardProps } from '../../types/ThemeCardProps';

export function ThemeCard({ portalName, label, concept, swatches, isSelected }: ThemeCardProps) {
  return (
    <View style={[styles.card, isSelected && styles.selected]}>
      <Text style={styles.overline}>{`${portalName} Portal`}</Text>
      <Text style={styles.title}>{label}</Text>
      <View style={styles.swatches}>
        {swatches.map((swatch) => <View key={swatch} style={[styles.swatch, { backgroundColor: swatch }]} />)}
      </View>
      <Text style={styles.concept}>{concept}</Text>
    </View>
  );
}

const styles = StyleSheet.create({
  card: { flex: 1, backgroundColor: colors.surface, borderRadius: radius.md, padding: spacing.lg, gap: spacing.sm, borderWidth: 2, borderColor: 'transparent', ...shadows.card },
  selected: { borderColor: colors.gold },
  overline: { ...typography.overline, color: colors.gold },
  title: { ...typography.title, color: colors.primaryDark },
  swatches: { flexDirection: 'row', gap: spacing.xs },
  swatch: { width: 36, height: 36, borderRadius: radius.sm, borderWidth: 1, borderColor: 'rgba(0,0,0,0.08)' },
  concept: { ...typography.caption, color: colors.mutedText },
});
