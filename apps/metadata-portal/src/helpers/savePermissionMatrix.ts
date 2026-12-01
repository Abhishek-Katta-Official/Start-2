import { identityAdminApi } from '@matrimony/api-client';

export const savePermissionMatrix = (edits: Record<string, string[]>) =>
  Promise.all(Object.entries(edits).map(([roleId, codes]) => identityAdminApi.setRolePermissions(roleId, codes)));
