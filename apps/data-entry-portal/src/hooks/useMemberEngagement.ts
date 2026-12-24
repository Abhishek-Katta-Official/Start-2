import { isPermissionMissing } from '../helpers/isPermissionMissing';
import { useAssistedInterests } from './useAssistedInterests';
import { useAssistedShortlist } from './useAssistedShortlist';
import { useEngagementPermission } from './useEngagementPermission';

export function useMemberEngagement(memberUserId: string) {
  const interests = useAssistedInterests(memberUserId);
  const permission = useEngagementPermission(memberUserId);
  const { shortlist, add, remove } = useAssistedShortlist(memberUserId, permission.canShortlist);
  const error = interests.inbox.error ?? interests.act.error ?? interests.send.error ?? shortlist.error ?? add.error ?? remove.error ?? permission.error;
  const isLimited = permission.isKnown && !(permission.canSend && permission.canAnswer && permission.canShortlist);
  return { interests, permission, shortlist, add, remove, error: isPermissionMissing(error) ? null : error, needsPermission: isLimited || isPermissionMissing(error) };
}
