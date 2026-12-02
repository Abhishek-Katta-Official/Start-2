import type { MemberUserLink } from '@matrimony/api-client';
import type { LinkedUsers } from './LinkedUsers';

export interface SelectedLinkActionsProps {
  users: LinkedUsers;
  link: MemberUserLink;
}
