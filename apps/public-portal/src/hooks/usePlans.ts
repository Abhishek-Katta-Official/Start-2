import { useQuery } from '@tanstack/react-query';
import { router, type Href } from 'expo-router';
import { subscriptionsApi } from '@matrimony/api-client';

export function usePlans(isSignedIn: boolean) {
  const plans = useQuery({ queryKey: ['plans'], queryFn: subscriptionsApi.listPlans });
  const mine = useQuery({ queryKey: ['subscriptions', 'me'], queryFn: subscriptionsApi.readMine, enabled: isSignedIn, refetchInterval: (query) => (query.state.data?.pendingPayments.length ? 3000 : false) });
  return { plans, mine, choose: (planCode: string) => router.push(`/checkout?plan=${encodeURIComponent(planCode)}` as Href), membershipPlans: plans.data?.filter((plan) => plan.kind === 'MembershipPlan') ?? [] };
}
