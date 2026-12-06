import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { subscriptionsApi } from '@matrimony/api-client';

export function usePlans(isSignedIn: boolean) {
  const queryClient = useQueryClient();
  const plans = useQuery({ queryKey: ['plans'], queryFn: subscriptionsApi.listPlans });
  const mine = useQuery({ queryKey: ['subscriptions', 'me'], queryFn: subscriptionsApi.readMine, enabled: isSignedIn, refetchInterval: (query) => (query.state.data?.pendingPayments.length ? 3000 : false) });
  const subscriber = useMutation({ mutationFn: (planCode: string) => subscriptionsApi.subscribe(planCode), onSuccess: () => queryClient.invalidateQueries({ queryKey: ['subscriptions', 'me'] }) });
  return { plans, mine, subscriber, membershipPlans: plans.data?.filter((plan) => plan.kind === 'MembershipPlan') ?? [] };
}
