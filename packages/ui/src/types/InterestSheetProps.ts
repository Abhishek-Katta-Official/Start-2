import type { ReactNode } from 'react';

export interface InterestSheetProps {
  isVisible: boolean;
  title: string;
  message?: string;
  isLoading?: boolean;
  hasFailed?: boolean;
  onRetry?: () => void;
  onClose: () => void;
  children: ReactNode;
}