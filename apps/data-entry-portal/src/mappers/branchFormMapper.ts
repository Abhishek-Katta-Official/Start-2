import type { BranchDetailsRequest, BranchRecord, CreateBranchRequest, Tenant, UpdateBranchRequest } from '@matrimony/api-client';
import { branchKinds } from '../constants/branchKinds';
import { toNoteOrNull } from '../helpers/toNoteOrNull';
import type { BranchFormValues } from '../types/forms/BranchFormValues';

export const emptyBranchForm: BranchFormValues = { tenantName: '', code: '', name: '', kind: 'Local branch', city: '', address: '', phoneNumber: '', email: '', timeZoneId: 'Asia/Kolkata' };

export const describeBranchKind = (code: string) => branchKinds.find((kind) => kind.code === code)?.title ?? code;

export const mapBranchForm = (branch: BranchRecord): BranchFormValues => ({
  tenantName: '',
  code: branch.code,
  name: branch.name,
  kind: describeBranchKind(branch.kind),
  city: branch.city,
  address: branch.address,
  phoneNumber: branch.phoneNumber,
  email: branch.email ?? '',
  timeZoneId: branch.timeZoneId,
});

const mapDetails = (values: BranchFormValues): BranchDetailsRequest => ({
  name: values.name.trim(),
  kind: branchKinds.find((kind) => kind.title === values.kind)?.code ?? values.kind,
  city: values.city.trim(),
  address: values.address.trim(),
  phoneNumber: values.phoneNumber.trim(),
  email: toNoteOrNull(values.email),
  timeZoneId: values.timeZoneId.trim(),
});

export const mapUpdateBranchRequest = (values: BranchFormValues, expectedRevision: number): UpdateBranchRequest => ({ ...mapDetails(values), expectedRevision });

export const mapCreateBranchRequest = (values: BranchFormValues, tenants: Tenant[]): CreateBranchRequest => ({
  ...mapDetails(values),
  code: values.code.trim(),
  tenantId: (tenants.length === 1 ? tenants[0] : tenants.find((tenant) => tenant.name === values.tenantName))?.id ?? null,
});
