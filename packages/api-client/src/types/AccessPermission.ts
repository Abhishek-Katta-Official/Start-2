export interface AccessPermission {
  id: string;
  code: string;
  name: string;
  moduleCode: string;
  resource: string;
  action: string;
  description: string | null;
  isHighPrivilege: boolean;
  isActive: boolean;
}
