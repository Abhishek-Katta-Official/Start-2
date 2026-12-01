import type { AccessPermission } from '@matrimony/api-client';

export const groupPermissions = (permissions: AccessPermission[], search: string) => {
  const term = search.trim().toLowerCase();
  const matching = permissions.filter((permission) => !term || `${permission.code} ${permission.name}`.toLowerCase().includes(term));
  return [...new Set(matching.map((permission) => permission.moduleCode))].map((module) => ({ module, permissions: matching.filter((permission) => permission.moduleCode === module) }));
};

export const toggleCode = (codes: string[], code: string) => (codes.includes(code) ? codes.filter((item) => item !== code) : [...codes, code]);
