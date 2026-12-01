export interface WizardNavigation {
  stepIndex: number;
  select: (index: number) => void;
  advance: () => void;
}
