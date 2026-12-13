import type { ReactNode } from 'react';

export interface FormCardProps {
  title: string;
  subtitle?: string;
  overline?: string;
  isFeatured?: boolean;
  children?: ReactNode;
}
