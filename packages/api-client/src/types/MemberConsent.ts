export interface MemberConsent {
  id: string;
  consentType: string;
  consentVersion: string;
  isGranted: boolean;
  capturedOn: string;
  withdrawnOn: string | null;
  capturedByUserId: string | null;
  captureChannel: string;
  evidenceReference: string | null;
}
