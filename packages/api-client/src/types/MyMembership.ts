import type { MemberAccessGrant } from './MemberAccessGrant';
import type { MemberDetails } from './MemberDetails';
import type { MemberStatusChange } from './MemberStatusChange';
import type { MemberUserLink } from './MemberUserLink';

export interface MyMembership {
  details: MemberDetails;
  myLink: MemberUserLink | null;
  myGrants: MemberAccessGrant[];
  linkedUsers: MemberUserLink[];
  recentHistory: MemberStatusChange[];
}
