export interface NewTenantForm {
  code: string;
  tenantType: string;
  legalName: string;
  displayName: string;
  city: string;
  countryCode: string;
  defaultCurrency: string;
  defaultTimeZone: string;
  defaultCulture: string;
  primaryContactName: string;
  primaryContactEmail: string;
  primaryContactPhone: string;
  ownerEmail: string;
  defaultBranchName: string;
}
