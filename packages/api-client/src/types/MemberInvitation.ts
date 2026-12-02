import type { MemberUserLink } from './MemberUserLink';

export interface MemberInvitation {
  link: MemberUserLink;
  invitationCode: string;
}
