export interface VerificationChallenge {
  challengeId: string;
  destination: string;
  expiresOn: string;
  developmentCode: string | null;
}
