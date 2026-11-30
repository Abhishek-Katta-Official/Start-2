export interface StepFooterProps {
  isSaving: boolean;
  error: string | null;
  onSave: () => void;
  label?: string;
}
