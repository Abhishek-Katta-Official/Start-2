import type { PermissionMethod } from './PermissionMethod';

export interface MatchmakerPermission {
  id: string;
  actions: string[];
  method: PermissionMethod;
  note: string | null;
  recordedByName: string | null;
  grantedOn: string;
  expiresOn: string;
}
