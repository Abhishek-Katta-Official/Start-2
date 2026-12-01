import type { MemberAccount, MyProfile } from '@matrimony/api-client';

export interface ProfileStatusPanelProps {
  member: MemberAccount;
  profile: MyProfile | null;
}
