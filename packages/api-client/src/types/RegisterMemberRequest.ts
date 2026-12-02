import type { ConsentDecision } from './ConsentDecision';

export interface RegisterMemberRequest {
  registrationKind: 'Self' | 'FamilyManaged' | 'BureauAssisted';
  registrationChannel?: string | null;
  memberSourceCode?: string | null;
  memberUserId?: string | null;
  profileFor?: string | null;
  managerRelationship?: string | null;
  canManageMembership?: boolean | null;
  canEditProfile?: boolean | null;
  canReceiveNotifications?: boolean | null;
  branchId?: string | null;
  externalMemberReference?: string | null;
  registrationReference?: string | null;
  consents?: ConsentDecision[];
  idempotencyKey?: string | null;
}
