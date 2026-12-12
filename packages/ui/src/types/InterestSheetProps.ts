import type { ReactNode } from 'react';

export interface InterestSheetProps {
  isVisible: boolean;
  title: string;
  message?: string;
  onClose: () => void;
  children: ReactNode;
}
