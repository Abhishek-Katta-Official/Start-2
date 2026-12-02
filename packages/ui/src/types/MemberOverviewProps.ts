import type { MemberDetails } from '@matrimony/api-client';

export interface MemberOverviewProps {
  details: MemberDetails;
  onOpenProfile?: (memberUserId: string) => void;
}
