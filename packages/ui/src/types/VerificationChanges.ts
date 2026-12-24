import type { VerificationCase, VerificationType } from '@matrimony/api-client';
import type { VerificationStep } from './VerificationStep';

export interface VerificationChanges {
  step: VerificationStep | null;
  error: string | null;
  isBusy: boolean;
  open: (step: VerificationStep) => void;
  cancel: () => void;
  request: (type: VerificationType) => void;
  upload: (item: VerificationCase) => void;
  remove: (item: VerificationCase, evidenceId: string) => void;
  submit: (item: VerificationCase) => void;
  withdraw: (item: VerificationCase) => void;
  appeal: (item: VerificationCase, description: string) => void;
}
