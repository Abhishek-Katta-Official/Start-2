import { ActivityIndicator } from 'react-native';
import { useSession } from '@matrimony/api-client';
import { colors } from '@matrimony/config';
import { Notice, ResponsiveGrid, ScreenContainer, describeError } from '@matrimony/ui';
import { PlanCard } from '../components/plans/PlanCard';
import { usePlans } from '../hooks/usePlans';

export default function PlansScreen() {
  const session = useSession();
  const view = usePlans(!!session);
  return (
    <ScreenContainer overline="Phase 2 · Path A" title="Plans" subtitle="From Free to Ultra Luxury. A paid plan starts once the payment is confirmed; payment is simulated until Razorpay is connected.">
      {view.plans.isPending && <ActivityIndicator color={colors.primary} />}
      {view.mine.data && <Notice tone="info" title={`Your plan: ${view.mine.data.effectivePlanCode.replace('_', ' ')}`} message={`Unlocked: ${view.mine.data.featureCodes.join(', ') || 'basic features'}`} />}
      {view.subscriber.error && <Notice tone="danger" title={describeError(view.subscriber.error) ?? ''} />}
      <ResponsiveGrid>
        {view.membershipPlans.map((plan) => (
          <PlanCard key={plan.code} plan={plan} isCurrent={view.mine.data?.effectivePlanCode === plan.code} isPaymentPending={!!view.mine.data?.pendingPayments.some((pending) => pending.planCode === plan.code)} canSubscribe={!!session} onSubscribe={() => view.subscriber.mutate(plan.code)} />
        ))}
      </ResponsiveGrid>
    </ScreenContainer>
  );
}
