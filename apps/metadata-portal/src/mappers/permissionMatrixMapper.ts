import type { AccessPermission, AccessRole } from '@matrimony/api-client';
import type { PermissionMatrixRow } from '@matrimony/ui';
import { toggleCode } from '../helpers/groupPermissions';

export const editableRoles = (roles: AccessRole[]) => roles.filter((role) => role.code !== 'PLATFORM_SUPER_ADMIN');

export const codesFor = (role: AccessRole, edits: Record<string, string[]>) => edits[role.id] ?? role.permissionCodes;

export const mapMatrixRows = (permissions: AccessPermission[], roles: AccessRole[], edits: Record<string, string[]>): PermissionMatrixRow[] =>
  permissions.map((permission) => ({
    key: permission.code,
    label: `${permission.name}${permission.isHighPrivilege ? ' ⚑' : ''}`,
    values: roles.map((role) => (codesFor(role, edits).includes(permission.code) ? '✓' : '—')),
  }));

export const toggleMatrixCell = (roles: AccessRole[], edits: Record<string, string[]>, permissionCode: string, columnIndex: number) => ({
  ...edits,
  [roles[columnIndex].id]: toggleCode(codesFor(roles[columnIndex], edits), permissionCode),
});
