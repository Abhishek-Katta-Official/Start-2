import { StyleSheet, Text, View } from 'react-native';
import { colors, spacing, typography } from '@matrimony/config';
import { FormCard, PremiumButton, StatusBadge } from '@matrimony/ui';
import type { PlanCardProps } from '../../types/PlanCardProps';

export function PlanCard({ plan, isCurrent, canSubscribe, onSubscribe }: PlanCardProps) {
  return (
    <FormCard title={plan.name} subtitle={plan.tagline}>
      <Text style={styles.price}>{plan.priceLabel}</Text>
      <View style={styles.features}>
        {plan.features.map((feature) => (
          <Text key={feature} style={styles.feature}>✓  {feature}</Text>
        ))}
      </View>
      {isCurrent && <StatusBadge label="Current plan" tone="verified" />}
      {!isCurrent && canSubscribe && <PremiumButton label={`Choose ${plan.name}`} variant={plan.code === 'PREMIUM' ? 'gold' : 'secondary'} onPress={onSubscribe} />}
    </FormCard>
  );
}

const styles = StyleSheet.create({
  price: { ...typography.displayMedium, color: colors.primary },
  features: { gap: spacing.xs },
  feature: { ...typography.body, color: colors.text },
});
