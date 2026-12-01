import type { UserSummary } from '@matrimony/api-client';
import { humanize, type DataTableRow } from '@matrimony/ui';
import { describeUser, formatMoment } from '../helpers/describeUser';

export const userColumns = ['User', 'Role', 'Contact', 'Last sign-in', 'Status'] as const;

export const mapUserRows = (users: UserSummary[] | undefined, onSelect: (id: string) => void): DataTableRow[] =>
  (users ?? []).map((user) => ({
    key: user.id,
    cells: [describeUser(user), humanize(user.role), [user.email, user.phoneNumber].filter(Boolean).join(' · ') || '—', formatMoment(user.lastSignInOn), user.status],
    onPress: () => onSelect(user.id),
  }));
