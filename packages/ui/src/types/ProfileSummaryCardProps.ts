import type { ReactNode } from 'react';

export interface ProfileSummaryCardProps {
  name: string;
  initials: string;
  meta: string;
  matchLabel?: string;
  badges?: readonly string[];
  children?: ReactNode;
}
