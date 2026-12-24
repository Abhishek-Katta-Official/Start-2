import type { ReactNode } from 'react';

export interface CompactHeaderProps {
  title: string;
  topInset: number;
  onMenuPress: () => void;
  accessory?: ReactNode;
}
