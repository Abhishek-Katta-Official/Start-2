import type { UserDetails } from '@matrimony/api-client';
import type { UserDetailsView } from './UserDetailsView';

export interface UserTabProps {
  user: UserDetails;
  view: UserDetailsView;
}
