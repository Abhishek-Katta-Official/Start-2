import type { MemberAccount, MyProfile, PartnerPreference } from '@matrimony/api-client';

export interface MemberRecordSources {
  account: MemberAccount | null | undefined;
  profile: MyProfile | null | undefined;
  preferences: PartnerPreference | null | undefined;
}
