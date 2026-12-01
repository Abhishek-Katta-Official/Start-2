import { StyleSheet, Text, View } from 'react-native';
import { colors, radius, shadows, spacing, typography } from '@matrimony/config';
import type { PlanCardProps } from '../../types/PlanCardProps';

const featuredCode = 'PREMIUM';

export function PlanCard({ plan }: PlanCardProps) {
  const isDark = plan.code.includes('LUXURY');
  return (
    <View style={[styles.card, plan.code === featuredCode && styles.featured, isDark && styles.dark]}>
      <Text style={styles.tagline}>{plan.tagline}</Text>
      <Text style={[styles.name, isDark && styles.onDark]}>{plan.name}</Text>
      <Text style={[styles.price, isDark && styles.priceOnDark]}>{plan.priceLabel}</Text>
      {(plan.features.length ? plan.features : ['No gated features']).map((feature) => (
        <Text key={feature} style={[styles.feature, isDark && styles.onDark]}>{`✓  ${feature}`}</Text>
      ))}
    </View>
  );
}

const styles = StyleSheet.create({
  card: { flex: 1, backgroundColor: colors.surface, borderRadius: radius.lg, padding: spacing.lg, gap: spacing.sm, ...shadows.card },
  featured: { borderWidth: 2, borderColor: colors.gold, ...shadows.raised },
  dark: { backgroundColor: colors.primaryDark },
  tagline: { ...typography.overline, color: colors.gold },
  name: { ...typography.headline, color: colors.primaryDark },
  price: { ...typography.displayMedium, color: colors.primary },
  priceOnDark: { color: colors.goldLight },
  feature: { ...typography.body, color: colors.text },
  onDark: { color: colors.onPrimary },
});
