import { useQuery, useQueryClient } from '@tanstack/react-query';
import { nullWhenNotFound, onboardingApi, useSession } from '@matrimony/api-client';
import { useAsyncAction, useFormState } from '@matrimony/ui';

export function useOnboardingCase(userId: string) {
  const client = useQueryClient();
  const onboarding = useQuery({ queryKey: ['onboarding', 'case', userId], queryFn: () => onboardingApi.read(userId).catch(nullWhenNotFound) });
  const action = useAsyncAction();
  const form = useFormState({ stepCode: [] as string[], reason: '' });
  const run = (work: () => Promise<unknown>) => action.run(() => work().then(() => client.invalidateQueries({ queryKey: ['onboarding'] })));
  return { onboarding, action, form, run, actorUserId: useSession()?.user.userId ?? '' };
}
