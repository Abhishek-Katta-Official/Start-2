import type { ButtonVariant } from './ButtonVariant';

export interface ActionItem {
  label: string;
  onPress: () => void;
  variant?: ButtonVariant;
}
