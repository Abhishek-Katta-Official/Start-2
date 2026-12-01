import type { MemberAccount, ProfileCard } from '@matrimony/api-client';

const profileStatusLabels: Record<string, string> = { Submitted: 'Pending', Published: 'Active' };

export const describeMemberStatus = (account: MemberAccount, profile: ProfileCard | undefined) =>
  account.status !== 'Active' ? account.status : profile ? profileStatusLabels[profile.status] ?? profile.status : 'No profile';
