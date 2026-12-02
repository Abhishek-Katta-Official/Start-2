import type { MemberDetails } from '@matrimony/api-client';

export interface MemberTabContentProps {
  tab: string;
  details: MemberDetails;
  onOpenProfile?: (memberUserId: string) => void;
}
