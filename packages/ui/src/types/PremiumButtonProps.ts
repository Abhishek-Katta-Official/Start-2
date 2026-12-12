import type { ButtonVariant } from './ButtonVariant';

export interface PremiumButtonProps {
  label: string;
  variant?: ButtonVariant;
  onPress?: () => void;
  accessibilityLabel?: string;
  isDisabled?: boolean;
}
