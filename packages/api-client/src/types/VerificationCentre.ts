import type { VerificationCase } from './VerificationCase';
import type { VerificationType } from './VerificationType';

export interface VerificationCentre {
  types: VerificationType[];
  cases: VerificationCase[];
}
