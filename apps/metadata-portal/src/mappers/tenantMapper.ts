import type { Tenant, TenantAuditEntry, TenantDetails, TenantInvitation, TenantStatusChange } from '@matrimony/api-client';
import { colors } from '@matrimony/config';
import { humanize, type ActionItem, type DataTableRow, type InfoCardProps } from '@matrimony/ui';
import { tenantActionLabels } from '../constants/tenantOptions';

const tabFilters: Record<string, (tenant: Tenant) => boolean> = {
  Provisioning: (tenant) => tenant.status === 'Provisioning',
  Active: (tenant) => tenant.status === 'Active',
  Suspended: (tenant) => tenant.status === 'Suspended',
  Closing: (tenant) => tenant.status === 'ClosurePending' || tenant.status === 'Closed',
};

const formatDate = (value: string | null) => (value ? new Date(value).toLocaleDateString() : '—');

export const filterTenants = (tenants: Tenant[] | undefined, tab: string) => (tenants ?? []).filter((tenant) => tabFilters[tab]?.(tenant) ?? true);

export const mapTenantCards = (tenants: Tenant[] | undefined): InfoCardProps[] => {
  const all = tenants ?? [];
  return [
    { title: 'Active', value: String(all.filter((tenant) => tenant.status === 'Active').length), description: 'Bureaus working on the platform.', accentColor: colors.success },
    { title: 'Provisioning', value: String(all.filter((tenant) => tenant.status === 'Provisioning').length), description: 'Waiting for readiness checks and activation.', accentColor: colors.info },
    { title: 'Suspended', value: String(all.filter((tenant) => tenant.status === 'Suspended').length), description: 'Staff cannot sign in; data is kept.', accentColor: colors.warning },
    { title: 'Closing or closed', value: String(all.filter((tenant) => tenant.status === 'ClosurePending' || tenant.status === 'Closed').length), description: 'Closure and retention in progress or done.', accentColor: colors.danger },
  ];
};

export const mapTenantRows = (tenants: Tenant[], onSelect: (id: string) => void): DataTableRow[] =>
  tenants.map((tenant) => ({
    key: tenant.id,
    cells: [`${tenant.name} · ${tenant.city}`, tenant.code, humanize(tenant.tenantType), formatDate(tenant.createdOn), humanize(tenant.status)],
    onPress: () => onSelect(tenant.id),
  }));

export const mapTenantFacts = (details: TenantDetails): string[] => [
  `Legal name: ${details.legalName}`,
  `Code ${details.code} · ${humanize(details.tenantType)} · ${details.city}, ${details.countryCode}`,
  `${details.defaultCurrency} · ${details.defaultTimeZone} · ${details.defaultCulture}`,
  `Contact: ${details.primaryContactName ?? '—'} ${details.primaryContactEmail ?? ''} ${details.primaryContactPhone ?? ''}`.trim(),
  `Created ${formatDate(details.createdOn)} · activated ${formatDate(details.activatedOn)} · suspended ${formatDate(details.suspendedOn)}`,
  details.provisioning ? `Provisioning ${humanize(details.provisioning.status)} at ${humanize(details.provisioning.currentStep)} (retries ${details.provisioning.retryCount}${details.provisioning.lastErrorCode ? `, last error ${details.provisioning.lastErrorCode}` : ''})` : 'No provisioning job',
];

export const mapLifecycleActions = (details: TenantDetails, onAction: (action: string) => void): ActionItem[] =>
  details.availableActions.map((action) => ({
    label: tenantActionLabels[action] ?? humanize(action),
    onPress: () => onAction(action),
    variant: action === 'Activate' || action === 'Reactivate' ? 'primary' : 'ghost',
  }));

export const mapHistoryRows = (history: TenantStatusChange[] | undefined): DataTableRow[] =>
  (history ?? []).map((entry) => ({
    key: entry.id,
    cells: [formatDate(entry.changedOn), humanize(entry.action), `${entry.fromStatus ? humanize(entry.fromStatus) : '—'} → ${humanize(entry.toStatus)}`, entry.reason ?? '—'],
  }));

export const mapInvitationRows = (invitations: TenantInvitation[] | undefined, onSelect: (id: string) => void): DataTableRow[] =>
  (invitations ?? []).map((invitation) => ({
    key: invitation.id,
    cells: [invitation.email, invitation.roleCode, formatDate(invitation.expiresOn), String(invitation.sentCount), invitation.status],
    onPress: () => onSelect(invitation.id),
  }));

export const mapAuditRows = (audit: TenantAuditEntry[] | undefined): DataTableRow[] =>
  (audit ?? []).map((entry) => ({
    key: entry.id,
    cells: [formatDate(entry.occurredOn), entry.action, entry.changeSummary ?? '—', entry.reason ?? '—'],
  }));
