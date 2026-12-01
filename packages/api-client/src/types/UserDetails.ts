import type { AccountContact } from './AccountContact';
import type { LoginAttempt } from './LoginAttempt';
import type { PermissionOverride } from './PermissionOverride';
import type { RoleAssignment } from './RoleAssignment';
import type { SessionInfo } from './SessionInfo';
import type { TenantAccess } from './TenantAccess';
import type { UserSummary } from './UserSummary';

export interface UserDetails {
  summary: UserSummary;
  statusReason: string | null;
  lockedUntil: string | null;
  failedLoginCount: number;
  hasPassword: boolean;
  contacts: AccountContact[];
  roles: RoleAssignment[];
  overrides: PermissionOverride[];
  tenantAccess: TenantAccess[];
  sessions: SessionInfo[];
  loginAttempts: LoginAttempt[];
}
