import type { NotificationCategoryChoices } from './NotificationCategoryChoices';

export interface NotificationCategoryCardProps {
  category: NotificationCategoryChoices;
  onToggle: (choiceKey: string, isOn: boolean) => void;
}
