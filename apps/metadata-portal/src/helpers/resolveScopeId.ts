import type { BureauNames } from '@matrimony/ui';

export const resolveScopeId = (values: { scope: string; scopeName: string }, names: BureauNames) =>
  values.scope === 'Branch' ? names.branches.find((branch) => branch.name === values.scopeName)?.id ?? null
    : values.scope === 'Tenant' ? names.tenants.find((tenant) => tenant.name === values.scopeName)?.id ?? null : null;
