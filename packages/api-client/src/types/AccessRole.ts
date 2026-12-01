export interface AccessRole {
  id: string;
  code: string;
  name: string;
  description: string | null;
  scopeType: string;
  isSystemRole: boolean;
  isActive: boolean;
  permissionCodes: string[];
}
