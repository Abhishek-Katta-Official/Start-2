import { StyleSheet, Text, View } from 'react-native';
import { colors, radius, shadows, spacing, typography } from '@matrimony/config';
import type { FormCardProps } from '../../types/FormCardProps';

export function FormCard({ title, subtitle, children }: FormCardProps) {
  return (
    <View style={styles.card}>
      <View style={styles.heading}>
        <Text accessibilityRole="header" style={styles.title}>{title}</Text>
        {subtitle && <Text style={styles.subtitle}>{subtitle}</Text>}
      </View>
      <View style={styles.body}>{children}</View>
    </View>
  );
}

const styles = StyleSheet.create({
  card: { backgroundColor: colors.surface, borderRadius: radius.md, borderWidth: 1, borderColor: colors.border, borderTopWidth: 3, borderTopColor: colors.gold, padding: spacing.lg, gap: spacing.md, ...shadows.card },
  heading: { gap: spacing.xxs },
  title: { ...typography.headline, color: colors.primaryDark },
  subtitle: { ...typography.body, color: colors.mutedText },
  body: { gap: spacing.md },
});
