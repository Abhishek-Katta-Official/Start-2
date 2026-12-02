import type { MemberAccount } from './MemberAccount';
import type { MemberRegistration } from './MemberRegistration';
import type { MemberTenant } from './MemberTenant';
import type { MemberUserLink } from './MemberUserLink';

export interface MemberDetails {
  member: MemberAccount;
  primaryManager: MemberUserLink | null;
  primaryTenant: MemberTenant | null;
  currentBranchId: string | null;
  registration: MemberRegistration | null;
  tags: string[];
  availableActions: string[];
  allowedOperations: string[];
  accessRole: 'Self' | 'Manager' | 'Staff' | 'None';
}
