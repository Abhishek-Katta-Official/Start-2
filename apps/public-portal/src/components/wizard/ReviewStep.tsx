import { useMutation, useQueryClient } from '@tanstack/react-query';
import { router } from 'expo-router';
import { profilesApi, ApiError } from '@matrimony/api-client';
import { FormCard, InfoCard, Notice, ResponsiveGrid } from '@matrimony/ui';
import type { WizardStepProps } from '../../types/WizardStepProps';
import { StepFooter } from '../StepFooter';

export function ReviewStep({ profile }: WizardStepProps) {
  const queryClient = useQueryClient();
  const submitter = useMutation({
    mutationFn: profilesApi.submit,
    onSuccess: (submitted) => {
      queryClient.setQueryData(['profile', 'me'], submitted);
      router.navigate('/profile');
    },
  });

  const details = submitter.error instanceof ApiError ? submitter.error.details : [];
  const canSubmit = profile?.status === 'Draft' || profile?.status === 'Rejected';

  return (
    <FormCard title="Review and submit" subtitle="A matchmaker verifies your profile before it becomes visible.">
      <ResponsiveGrid>
        <InfoCard title="Completion" value={`${profile?.completionPercent ?? 0}%`} description={`${profile?.completedSections.length ?? 0} of 6 sections complete`} />
        <InfoCard title="Status" value={profile?.status ?? 'Not started'} description="Draft until you submit." />
      </ResponsiveGrid>
      {profile && profile.missingFields.length > 0 && <Notice tone="warning" title="Missing mandatory fields" items={profile.missingFields} />}
      {details.length > 0 && <Notice tone="danger" title="Fix these before submitting" items={details} />}
      {!canSubmit && profile && <Notice tone="info" title={`Your profile is ${profile.status}.`} />}
      {canSubmit && (
        <StepFooter
          isSaving={submitter.isPending}
          error={details.length > 0 ? null : submitter.error instanceof Error ? submitter.error.message : null}
          onSave={() => submitter.mutate()}
          label="Submit for verification"
        />
      )}
    </FormCard>
  );
}
