import type { OverflowAction } from './OverflowAction';

export interface OverflowMenuProps {
  actions: readonly OverflowAction[];
  label?: string;
  title?: string;
}
