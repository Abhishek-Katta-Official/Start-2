import { StyleSheet, Text, View } from 'react-native';
import { colors, radius, shadows, spacing, typography } from '@matrimony/config';
import type { FormCardProps } from '../../types/FormCardProps';
import { SkinAccent } from '../skin/SkinAccent';

export function FormCard({ title, subtitle, overline, isFeatured = false, children }: FormCardProps) {
  return (
    <View style={[styles.card, isFeatured && styles.featured]}>
      {isFeatured && <SkinAccent kind="edge" style={styles.edge} />}
      <View style={styles.heading}>
        {overline && <Text style={styles.overline}>{overline}</Text>}
        <Text accessibilityRole="header" style={styles.title}>{title}</Text>
        {subtitle && <Text style={styles.subtitle}>{subtitle}</Text>}
      </View>
      <View style={styles.body}>{children}</View>
    </View>
  );
}

const styles = StyleSheet.create({
  card: { backgroundColor: colors.surface, borderRadius: radius.md, borderWidth: 1, borderColor: colors.border, padding: spacing.lg, overflow: 'hidden', gap: spacing.md, ...shadows.card },
  featured: { borderColor: colors.gold },
  edge: { position: 'absolute', top: 0, left: 0, right: 0 },
  heading: { gap: spacing.xxs },
  overline: { ...typography.overline, color: colors.gold },
  title: { ...typography.headline, color: colors.primaryDark },
  subtitle: { ...typography.body, color: colors.mutedText },
  body: { gap: spacing.md },
});
