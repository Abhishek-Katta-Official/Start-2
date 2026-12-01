import type { MemberAccount, ProfileCard } from '@matrimony/api-client';
import { humanize } from '@matrimony/ui';
import { describeProfileMeta } from '../helpers/describeProfileMeta';
import type { AssignedMemberCard } from '../types/AssignedMemberCard';

export const mapAssignedMemberCard = (member: MemberAccount, card: ProfileCard | undefined): AssignedMemberCard => ({
  key: member.id,
  name: card?.displayName ?? 'Profile not started',
  initials: card?.initials ?? '?',
  meta: card ? describeProfileMeta(card) : `Profile for ${humanize(member.profileFor)}`,
  matchLabel: `Path: ${humanize(member.matchmakingPath)}`,
  badges: card ? [card.status] : [],
});

export const mapAssignedMemberCards = (members: MemberAccount[] | undefined, profiles: ProfileCard[] | undefined): AssignedMemberCard[] =>
  (members ?? []).map((member) => mapAssignedMemberCard(member, profiles?.find((item) => item.ownerUserId === member.userId)));
