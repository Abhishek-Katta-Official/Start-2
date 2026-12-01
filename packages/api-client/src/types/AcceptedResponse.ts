import type { VerificationChallenge } from './VerificationChallenge';

export interface AcceptedResponse {
  message: string;
  challenge: VerificationChallenge | null;
}
