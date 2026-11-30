import { ActivityIndicator, StyleSheet, Text, View } from 'react-native';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { subscriptionsApi, useSession } from '@matrimony/api-client';
import { colors, spacing, typography } from '@matrimony/config';
import { FormCard, Notice, PremiumButton, ResponsiveGrid, ScreenContainer, StatusBadge } from '@matrimony/ui';
import { describeError } from '../helpers/describeError';

export default function PlansScreen() {
  const session = useSession();
  const queryClient = useQueryClient();
  const plans = useQuery({ queryKey: ['plans'], queryFn: subscriptionsApi.listPlans });
  const mine = useQuery({ queryKey: ['subscriptions', 'me'], queryFn: subscriptionsApi.readMine, enabled: !!session });
  const subscriber = useMutation({
    mutationFn: (planCode: string) => subscriptionsApi.subscribe(planCode),
    onSuccess: (saved) => queryClient.setQueryData(['subscriptions', 'me'], saved),
  });

  const membershipPlans = plans.data?.filter((plan) => plan.kind === 'MembershipPlan') ?? [];

  return (
    <ScreenContainer overline="Phase 2 · Path A" title="Plans" subtitle="From Free to Ultra Luxury. Payment is simulated until Razorpay is connected.">
      {plans.isPending && <ActivityIndicator color={colors.primary} />}
      {mine.data && <Notice tone="info" title={`Your plan: ${mine.data.effectivePlanCode.replace('_', ' ')}`} message={`Unlocked: ${mine.data.featureCodes.join(', ') || 'basic features'}`} />}
      {subscriber.error && <Notice tone="danger" title={describeError(subscriber.error) ?? ''} />}
      <ResponsiveGrid>
        {membershipPlans.map((plan) => {
          const isCurrent = mine.data?.effectivePlanCode === plan.code;
          return (
            <FormCard key={plan.code} title={plan.name} subtitle={plan.tagline}>
              <Text style={styles.price}>{plan.priceLabel}</Text>
              <View style={styles.features}>
                {plan.features.map((feature) => (
                  <Text key={feature} style={styles.feature}>✓  {feature}</Text>
                ))}
              </View>
              {isCurrent ? (
                <StatusBadge label="Current plan" tone="verified" />
              ) : session ? (
                <PremiumButton label={`Choose ${plan.name}`} variant={plan.code === 'PREMIUM' ? 'gold' : 'secondary'} onPress={() => subscriber.mutate(plan.code)} />
              ) : null}
            </FormCard>
          );
        })}
      </ResponsiveGrid>
    </ScreenContainer>
  );
}

const styles = StyleSheet.create({
  price: { ...typography.displayMedium, color: colors.primary },
  features: { gap: spacing.xs },
  feature: { ...typography.body, color: colors.text },
});
