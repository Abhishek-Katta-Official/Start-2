import { mapEngagementPermission } from '../mappers/engagementPermissionMapper';
import { useDeskMember } from './useDeskMember';

export function useEngagementPermission(memberUserId: string) {
  const detail = useDeskMember(memberUserId);
  return { ...mapEngagementPermission(detail.data?.member.allowedActions ?? []), isKnown: detail.isSuccess, error: detail.error };
}
