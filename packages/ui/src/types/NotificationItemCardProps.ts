import type { OverflowAction } from './OverflowAction';

export interface NotificationItemCardProps {
  title: string;
  body: string;
  time: string;
  isUnread: boolean;
  countLabel: string | null;
  openLabel: string | null;
  actions: readonly OverflowAction[];
  onOpen: () => void;
}
