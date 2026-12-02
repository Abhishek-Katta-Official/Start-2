import { onboardingApi } from '@matrimony/api-client';
import { ActionRow, ChoiceChips, FormCard, TextField } from '@matrimony/ui';
import type { OnboardingStaffActionsProps } from '../../types/OnboardingStaffActionsProps';

export function OnboardingStaffActions({ userId, view }: OnboardingStaffActionsProps) {
  const { form, run } = view;
  const overridable = (view.onboarding.data?.steps ?? []).filter((step) => step.canBeOverridden && step.status === 'Pending').map((step) => step.code);
  return (
    <>
      <ActionRow actions={[
        { label: 'Assign to me', onPress: () => run(() => onboardingApi.assign(userId, view.actorUserId)) },
        { label: 'Submit for review', onPress: () => run(() => onboardingApi.submit(userId)), variant: 'secondary' },
        { label: 'Approve and publish', onPress: () => run(() => onboardingApi.approve(userId)), variant: 'gold' },
      ]} />
      <FormCard title="Decisions that need a reason" subtitle="Rejections go back to the member; overrides and cancellations are recorded in the case history.">
        <TextField label="Reason" value={form.values.reason} onChangeText={form.bind('reason')} multiline />
        <ChoiceChips label="Step to override" options={overridable} selected={form.values.stepCode} onChange={form.bind('stepCode')} />
        <ActionRow actions={[
          { label: 'Reject profile', onPress: () => run(() => onboardingApi.reject(userId, form.values.reason)), variant: 'secondary' },
          { label: 'Override step', onPress: () => run(() => onboardingApi.overrideStep(userId, form.values.stepCode[0] ?? '', form.values.reason)) },
          { label: 'Cancel onboarding', onPress: () => run(() => onboardingApi.cancel(userId, form.values.reason)), variant: 'ghost' },
        ]} />
      </FormCard>
    </>
  );
}
