import type { TenantProvisioning } from './TenantProvisioning';

export interface TenantDetails {
  id: string;
  code: string;
  tenantType: string;
  status: string;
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
  createdOn: string;
  activatedOn: string | null;
  suspendedOn: string | null;
  closureRequestedOn: string | null;
  closedOn: string | null;
  version: string;
  availableActions: string[];
  missingReadinessChecks: string[];
  provisioning: TenantProvisioning | null;
}
