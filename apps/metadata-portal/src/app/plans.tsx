import { ActivityIndicator } from 'react-native';
import { useQuery } from '@tanstack/react-query';
import { subscriptionsApi } from '@matrimony/api-client';
import { colors } from '@matrimony/config';
import { Notice, ResponsiveGrid, ScreenContainer } from '@matrimony/ui';
import { PlanCard } from '../components/plans/PlanCard';

export default function PlansScreen() {
  const plans = useQuery({ queryKey: ['plans'], queryFn: subscriptionsApi.listPlans });
  return (
    <ScreenContainer overline="Back office · commerce" title="Plans and Feature Gates" subtitle="Plans from Free to Ultra Luxury and the features each plan unlocks.">
      {plans.isPending && <ActivityIndicator color={colors.primary} />}
      {plans.error && <Notice tone="danger" title="Could not load plans. Check that the API is running." />}
      <ResponsiveGrid>
        {plans.data?.map((plan) => <PlanCard key={plan.code} plan={plan} />)}
      </ResponsiveGrid>
    </ScreenContainer>
  );
}
