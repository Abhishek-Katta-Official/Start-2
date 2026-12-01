import type { ProfileCard } from '@matrimony/api-client';
import type { CurationMember } from './CurationMember';

export interface MemberCurationProps {
  member: CurationMember;
  published: ProfileCard[];
}
