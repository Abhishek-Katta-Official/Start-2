import type { FieldChange } from '@matrimony/api-client';
import type { HistoryContext } from './HistoryContext';

export interface SelectedChangeProps {
  change: FieldChange | null;
  context: HistoryContext;
}
