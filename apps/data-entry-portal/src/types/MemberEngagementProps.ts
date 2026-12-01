import type { ProfileCard } from '@matrimony/api-client';
import type { CurationMember } from './CurationMember';

export interface MemberEngagementProps {
  member: CurationMember;
  published: ProfileCard[];
}
