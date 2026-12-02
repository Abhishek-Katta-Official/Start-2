import type { BureauNames } from '../types/BureauNames';
import type { MemberReasonForm } from '../types/MemberReasonForm';

export const mapTenantTransfer = (values: MemberReasonForm, names: BureauNames) => ({
  tenantId: names.tenants.find((tenant) => tenant.name === values.kind)?.id ?? '',
  branchId: names.branches.find((branch) => branch.name === values.target)?.id ?? null,
});
