import type { ConfigurationDocument } from '@matrimony/api-client';
import { colors } from '@matrimony/config';
import { humanize, type DataTableRow, type InfoCardProps } from '@matrimony/ui';
import { router, type Href } from 'expo-router';
import type { Overview } from '../types/Overview';

const areaScreens: Record<string, { label: string; path: string }> = {
  'portal-ui': { label: 'Portal UI', path: '/portal-ui' },
  permissions: { label: 'Permissions', path: '/permissions' },
  'preference-profiles': { label: 'Preferences', path: '/preferences' },
  'preference-allocations': { label: 'Users', path: '/users' },
};

export const mapOverviewCards = (view: Overview): InfoCardProps[] => [
  { title: 'Users', value: String(view.users.data?.length ?? 0), description: 'Members and staff across tenants.', accentColor: colors.accentSapphire },
  { title: 'Staff', value: String(view.users.data?.filter((user) => user.role !== 'Member').length ?? 0), description: 'Matchmakers and admins.', accentColor: colors.accentEmerald },
  { title: 'Unpublished changes', value: String(view.configuration.data?.filter((document) => document.hasDraft).length ?? 0), description: 'Drafts waiting to publish.', accentColor: colors.warning },
  { title: 'Back-office queue', value: String(view.cases.data?.filter((item) => item.status === 'Pending' || item.status === 'Flagged').length ?? 0), description: 'Refunds, data requests, flags.', accentColor: colors.danger },
  { title: 'Tenants', value: String(view.tenants.data?.length ?? 0), description: 'Marriage bureaus on the platform.', accentColor: colors.accentAmber },
  { title: 'Portals', value: '3', description: 'Public, Data Entry and Metadata.', accentColor: colors.gold },
];

const lastChange = (document: ConfigurationDocument) => document.draftSavedOn ?? document.publishedOn;

export const mapConfigurationRows = (documents: ConfigurationDocument[] | undefined): DataTableRow[] =>
  [...(documents ?? [])]
    .sort((left, right) => (lastChange(right) ?? '').localeCompare(lastChange(left) ?? ''))
    .map((document) => ({
      key: `${document.area}/${document.key}`,
      cells: [areaScreens[document.area]?.label ?? humanize(document.area), humanize(document.key), lastChange(document) ? new Date(lastChange(document) ?? '').toLocaleString() : '—', document.hasDraft ? 'Draft' : 'Published'],
      onPress: () => router.push((areaScreens[document.area]?.path ?? '/') as Href),
    }));
