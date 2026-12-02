export interface MemberRegistration {
  id: string;
  memberId: string;
  sourceCode: string | null;
  sourceName: string | null;
  registrationKind: string;
  registrationChannel: string;
  registeredByUserId: string | null;
  registrationReference: string | null;
  referralMemberId: string | null;
  registeredOn: string;
  registrationStatus: string;
  metadata: string | null;
}
