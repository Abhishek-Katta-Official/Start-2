import type { VerificationChanges } from './VerificationChanges';
import type { VerificationCheckView } from './VerificationCheckView';

export interface VerificationStepProps {
  check: VerificationCheckView;
  changes: VerificationChanges;
}
