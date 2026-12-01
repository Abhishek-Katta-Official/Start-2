export interface SaveRoleRequest {
  code: string;
  name: string;
  description: string | null;
  scopeType: string;
  isActive: boolean;
}
