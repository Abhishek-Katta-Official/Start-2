import type { VerificationCase, VerificationEvidence, VerificationType } from '@matrimony/api-client';
import type { BadgeTone } from './BadgeTone';

export interface VerificationCheckView {
  type: VerificationType;
  latest: VerificationCase | null;
  statusLabel: string;
  statusTone: BadgeTone;
  details: string[];
  message: string | null;
  evidence: VerificationEvidence[];
  requestLabel: string | null;
}
