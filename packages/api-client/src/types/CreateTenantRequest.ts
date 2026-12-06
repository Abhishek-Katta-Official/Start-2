export interface CreateTenantRequest {
  code: string;
  tenantType: string;
  legalName: string;
  displayName: string;
  city: string;
  countryCode: string;
  defaultCurrency: string;
  defaultTimeZone: string;
  defaultCulture: string;
  primaryContactName: string | null;
  primaryContactEmail: string | null;
  primaryContactPhone: string | null;
  registrationReference: string | null;
  ownerEmail: string;
  defaultBranchName: string | null;
  idempotencyKey: string | null;
}
