export interface OtpChallenge {
  challengeId: string;
  phoneNumber: string;
  expiresOn: string;
  developmentCode: string | null;
}
