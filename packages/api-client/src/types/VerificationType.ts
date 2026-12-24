export interface VerificationType {
  code: string;
  title: string;
  badgeLabel: string;
  purpose: string;
  scopeStatement: string;
  consentText: string;
  acceptedEvidence: string[];
  validityMonths: number | null;
  policyVersion: string;
  isEnabled: boolean;
  canRequest: boolean;
}
