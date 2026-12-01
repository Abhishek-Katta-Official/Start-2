import type { ReactNode } from 'react';

export interface SettingRow {
  label: string;
  description?: string;
  control: ReactNode;
  isStacked?: boolean;
}
