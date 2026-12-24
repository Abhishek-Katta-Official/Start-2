import type { VerificationDecision } from './VerificationDecision';

export interface VerificationDecisionRequest {
  decision: VerificationDecision;
  reasonCode: string | null;
  notes: string | null;
}
