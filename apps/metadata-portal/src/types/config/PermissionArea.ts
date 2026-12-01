export interface PermissionArea {
  key: string;
  name: string;
  roles: readonly string[];
  permissions: readonly { key: string; label: string; defaults: readonly string[] }[];
}
