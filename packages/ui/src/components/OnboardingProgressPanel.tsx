import { humanize } from '../formatting/humanize';
import { mapOnboardingHistoryRows, mapOnboardingStepRows, onboardingHistoryColumns, onboardingStepColumns } from '../mappers/onboardingMapper';
import type { OnboardingProgressPanelProps } from '../types/OnboardingProgressPanelProps';
import { DataTable } from './DataTable';
import { InfoCard } from './InfoCard';
import { Notice } from './Notice';
import { ResponsiveGrid } from './ResponsiveGrid';

export function OnboardingProgressPanel({ onboarding, onOpenStep }: OnboardingProgressPanelProps) {
  return (
    <>
      <ResponsiveGrid>
        <InfoCard title="Onboarding progress" value={`${onboarding.progressPercent}%`} description={`${onboarding.completedRequiredSteps} of ${onboarding.requiredSteps} required steps done`} />
        <InfoCard title="Status" value={humanize(onboarding.status)} description={`Started through ${humanize(onboarding.channel)} · workflow ${onboarding.workflowVersion}`} />
      </ResponsiveGrid>
      {onboarding.openIssues.length > 0 && <Notice tone="info" title="What is left" message={onboarding.openIssues.map((issue) => issue.message).join(' ')} />}
      <DataTable title="Onboarding steps" columns={onboardingStepColumns} rows={mapOnboardingStepRows(onboarding.steps, onOpenStep)} />
      <DataTable title="History" columns={onboardingHistoryColumns} rows={mapOnboardingHistoryRows(onboarding)} hasStatusColumn={false} />
    </>
  );
}
