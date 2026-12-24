import type { ReactNode } from 'react';
import type { NotificationCategoryChoices } from './NotificationCategoryChoices';
import type { OverflowAction } from './OverflowAction';

export interface NotificationPreferencesPanelProps {
  categories: readonly NotificationCategoryChoices[];
  onToggle: (choiceKey: string, isOn: boolean) => void;
  isChanged: boolean;
  isSaving: boolean;
  onSave: () => void;
  moreActions: readonly OverflowAction[];
  children?: ReactNode;
}
