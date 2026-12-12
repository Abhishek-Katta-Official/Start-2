import { useMutation, useQuery } from '@tanstack/react-query';
import { subscriptionsApi } from '@matrimony/api-client';
import { openPaymentPage } from '../helpers/openPaymentPage';

export function useCheckout(planCode: string | undefined) {
  const plans = useQuery({ queryKey: ['plans'], queryFn: subscriptionsApi.listPlans });
  const pay = useMutation({ mutationFn: () => subscriptionsApi.subscribe(planCode ?? ''), onSuccess: (checkout) => openPaymentPage(checkout) });
  return { plans, pay, plan: plans.data?.find((plan) => plan.code === planCode && plan.isSelfService) ?? null };
}
