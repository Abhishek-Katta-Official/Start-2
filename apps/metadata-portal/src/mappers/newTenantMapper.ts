import type { CreateTenantRequest } from '@matrimony/api-client';
import type { NewTenantForm } from '../types/forms/NewTenantForm';

const optional = (value: string) => (value.trim() === '' ? null : value.trim());

export const emptyTenantForm: NewTenantForm = {
  code: '',
  tenantType: 'Bureau',
  legalName: '',
  displayName: '',
  city: '',
  countryCode: 'IN',
  defaultCurrency: 'INR',
  defaultTimeZone: 'Asia/Kolkata',
  defaultCulture: 'en-IN',
  primaryContactName: '',
  primaryContactEmail: '',
  primaryContactPhone: '',
  ownerEmail: '',
  defaultBranchName: '',
};

export const mapCreateTenantRequest = (form: NewTenantForm, idempotencyKey: string): CreateTenantRequest => ({
  code: form.code.trim(),
  tenantType: form.tenantType,
  legalName: form.legalName,
  displayName: form.displayName,
  city: form.city,
  countryCode: form.countryCode,
  defaultCurrency: form.defaultCurrency,
  defaultTimeZone: form.defaultTimeZone,
  defaultCulture: form.defaultCulture,
  primaryContactName: optional(form.primaryContactName),
  primaryContactEmail: optional(form.primaryContactEmail),
  primaryContactPhone: optional(form.primaryContactPhone),
  registrationReference: null,
  ownerEmail: form.ownerEmail.trim(),
  defaultBranchName: optional(form.defaultBranchName),
  idempotencyKey,
});
