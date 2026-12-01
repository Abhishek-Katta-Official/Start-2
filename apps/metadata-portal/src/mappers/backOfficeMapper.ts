import type { BackOfficeCase } from '@matrimony/api-client';
import { colors } from '@matrimony/config';
import { humanize, type DataTableRow, type InfoCardProps } from '@matrimony/ui';
import type { NewCaseForm } from '../types/forms/NewCaseForm';

const tabFilters: Record<string, (item: BackOfficeCase) => boolean> = {
  Queue: (item) => item.status === 'Pending' || item.status === 'Flagged',
  Approved: (item) => item.status === 'Approved',
  Rejected: (item) => item.status === 'Rejected',
};

export const filterCases = (cases: BackOfficeCase[] | undefined, tab: string) => (cases ?? []).filter((item) => tabFilters[tab]?.(item) ?? true);

const rupees = (amount: number) => `₹${amount.toLocaleString('en-IN')}`;

export const mapCaseCards = (cases: BackOfficeCase[] | undefined): InfoCardProps[] => {
  const all = cases ?? [];
  return [
    { title: 'Pending', value: String(all.filter((item) => item.status === 'Pending').length), description: 'Waiting for a decision.', accentColor: colors.warning },
    { title: 'Flagged', value: String(all.filter((item) => item.status === 'Flagged').length), description: 'Need a second look.', accentColor: colors.danger },
    { title: 'Refunds awaiting', value: rupees(all.filter((item) => item.type === 'Refund' && item.status === 'Pending').reduce((total, item) => total + (item.amount ?? 0), 0)), description: 'Pending refund requests.', accentColor: colors.info },
    { title: 'Resolved', value: String(all.filter((item) => item.status === 'Approved' || item.status === 'Rejected').length), description: 'Approved or rejected cases.', accentColor: colors.success },
  ];
};

export const mapCaseRows = (cases: BackOfficeCase[], onSelect: (id: string) => void): DataTableRow[] =>
  cases.map((item) => ({
    key: item.id,
    cells: [`${humanize(item.type)} · ${item.summary}`, item.amount !== null ? rupees(item.amount) : '—', new Date(item.createdOn).toLocaleDateString(), item.status],
    onPress: () => onSelect(item.id),
  }));

export const mapNewCase = (form: NewCaseForm) => ({
  type: form.type || 'Refund',
  memberUserId: null,
  summary: form.summary,
  amount: form.amount.trim() === '' || Number.isNaN(Number(form.amount)) ? null : Number(form.amount),
});
