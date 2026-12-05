import type { ShortlistItem, ShortlistTag } from '@matrimony/api-client';

export interface ShortlistItemCardProps {
  item: ShortlistItem;
  tags: readonly ShortlistTag[];
  isSelected: boolean;
  onToggleCompare: (itemId: string) => void;
}
