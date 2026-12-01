import type { ChecklistItem } from './ChecklistItem';

export interface ChecklistCardProps {
  title: string;
  items: readonly ChecklistItem[];
}
