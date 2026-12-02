import type { BureauNames } from '@matrimony/ui';
import type { ProfileFieldSettingValues } from '../types/forms/ProfileFieldSettingValues';

export const resolveProfileScopeId = (values: ProfileFieldSettingValues, names: BureauNames) =>
  values.scope === 'Branch' ? names.branches.find((branch) => branch.name === values.scopeName)?.id ?? null
    : values.scope === 'Tenant' ? names.tenants.find((tenant) => tenant.name === values.scopeName)?.id ?? null : null;
