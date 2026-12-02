import { useQuery, useQueryClient } from '@tanstack/react-query';
import { nullWhenNotFound, onboardingApi } from '@matrimony/api-client';
import { useAsyncAction } from '@matrimony/ui';

export function useMyOnboarding() {
  const client = useQueryClient();
  const onboarding = useQuery({ queryKey: ['onboarding', 'me'], queryFn: () => onboardingApi.readMine().catch(nullWhenNotFound) });
  const action = useAsyncAction();
  const run = (work: () => Promise<unknown>) => action.run(() => work().then(() => client.invalidateQueries({ queryKey: ['onboarding'] })));
  return { onboarding, action, start: () => run(onboardingApi.startMine), submit: () => run(onboardingApi.submitMine) };
}
