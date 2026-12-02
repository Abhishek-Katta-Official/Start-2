export interface OnboardingStep {
  code: string;
  label: string;
  guidance: string;
  sequence: number;
  isRequired: boolean;
  canBeOverridden: boolean;
  status: 'Pending' | 'Completed' | 'Overridden';
  completedOn: string | null;
  overrideReason: string | null;
}
