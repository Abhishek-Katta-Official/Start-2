import type { OnboardingCase } from '@matrimony/api-client';

export interface OnboardingProgressPanelProps {
  onboarding: OnboardingCase;
  onOpenStep?: (stepCode: string) => void;
}
