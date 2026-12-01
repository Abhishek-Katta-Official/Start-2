import type { ReactNode } from 'react';

export interface ScreenContainerProps {
  title: string;
  overline?: string;
  subtitle?: string;
  actions?: ReactNode;
  aside?: ReactNode;
  children?: ReactNode;
}
