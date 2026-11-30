import { ActivityIndicator, StyleSheet, Text, View } from 'react-native';
import { useQuery } from '@tanstack/react-query';
import { subscriptionsApi } from '@matrimony/api-client';
import { colors, spacing, typography } from '@matrimony/config';
import { FormCard, Notice, ResponsiveGrid, ScreenContainer, StatusBadge, humanize } from '@matrimony/ui';

export default function PlansScreen() {
  const plans = useQuery({ queryKey: ['plans'], queryFn: subscriptionsApi.listPlans });

  return (
    <ScreenContainer overline="Metadata Portal" title="Plans and Feature Gates" subtitle="The plan catalogue members see, with the features each plan unlocks.">
      {plans.isPending && <ActivityIndicator color={colors.primary} />}
      {plans.error && <Notice tone="danger" title="Could not load plans. Check that the API is running." />}
      <ResponsiveGrid>
        {plans.data?.map((plan) => (
          <FormCard key={plan.code} title={plan.name} subtitle={plan.tagline}>
            <Text style={styles.price}>{plan.priceLabel}</Text>
            <StatusBadge label={humanize(plan.kind)} tone={plan.kind === 'BureauService' ? 'premium' : 'verified'} />
            <View style={styles.list}>
              {plan.featureCodes.length === 0 && <Text style={styles.code}>No gated features</Text>}
              {plan.featureCodes.map((code) => (
                <Text key={code} style={styles.code}>{code}</Text>
              ))}
            </View>
          </FormCard>
        ))}
      </ResponsiveGrid>
    </ScreenContainer>
  );
}

const styles = StyleSheet.create({
  price: { ...typography.displayMedium, color: colors.primary },
  list: { gap: spacing.xxs },
  code: { ...typography.label, color: colors.mutedText },
});
