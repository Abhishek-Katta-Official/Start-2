import type { InterestAction } from '@matrimony/api-client';
import type { ButtonVariant } from './ButtonVariant';

export interface InterestActionOption {
  action: InterestAction;
  label: string;
  variant: ButtonVariant;
}
