export interface StepIndicatorProps {
  steps: readonly string[];
  currentIndex: number;
  completedSteps?: readonly number[];
  onSelect?: (index: number) => void;
}
