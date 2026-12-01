import type { AccessPermission, AccessRole } from '@matrimony/api-client';

export interface RoleEditorProps {
  role: AccessRole;
  permissions: AccessPermission[];
}
