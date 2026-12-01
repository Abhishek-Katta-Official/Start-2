import type { TimelineItem } from './TimelineItem';

export interface ChangeTimelineProps {
  title: string;
  items: readonly TimelineItem[];
  emptyMessage?: string;
}
