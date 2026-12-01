import type { FieldChange } from '@matrimony/api-client';
import type { DataTableRow } from '@matrimony/ui';
import { describeActor } from '../helpers/describeActor';
import { describeFieldLabel } from '../helpers/describeFieldLabel';
import { describeValue } from '../helpers/describeValue';
import { formatWhen } from '../helpers/formatWhen';
import { toFormKey } from '../helpers/toFormKey';
import type { HistoryContext } from '../types/HistoryContext';

export const historyColumns = ['Member', 'Field', 'Old → New', 'By', 'Status'] as const;

export const describeMember = (userId: string, context: HistoryContext) => {
  const entry = context.members.find((member) => member.userId === userId);
  return entry ? `${entry.code} · ${entry.name}` : 'Member';
};

export const mapHistoryRows = (changes: FieldChange[], context: HistoryContext, onSelect: (id: string) => void): DataTableRow[] =>
  changes.map((change) => ({
    key: change.id,
    cells: [
      describeMember(change.subjectUserId, context),
      `${describeFieldLabel(toFormKey(change))} · ${formatWhen(change.changedOn)}`,
      `${describeValue(change.oldValue)} → ${describeValue(change.newValue)}`,
      describeActor(change.changedBy, change.subjectUserId, context.actors),
      change.status === 'Reverted' ? 'Reverted' : 'Saved',
    ],
    onPress: () => onSelect(change.id),
  }));
