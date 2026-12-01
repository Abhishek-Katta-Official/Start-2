import { ApiError } from '@matrimony/api-client';
import { FormCard, InfoCard, Notice, ResponsiveGrid, describeError } from '@matrimony/ui';
import { useSubmitProfile } from '../../hooks/useSubmitProfile';
import type { WizardStepProps } from '../../types/WizardStepProps';
import { StepFooter } from '../StepFooter';

export function ReviewStep({ profile }: WizardStepProps) {
  const submitter = useSubmitProfile();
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
      {canSubmit && <StepFooter isSaving={submitter.isPending} error={details.length > 0 ? null : describeError(submitter.error)} onSave={() => submitter.mutate()} label="Submit for verification" />}
    </FormCard>
  );
}
