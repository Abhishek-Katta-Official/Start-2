import type { ReactNode } from 'react';

export interface FormCardProps {
  title: string;
  subtitle?: string;
  isFeatured?: boolean;
  children?: ReactNode;
}
