import type { ReactNode } from 'react';
import type { SettingRow } from './SettingRow';

export interface SettingsPanelProps {
  title: string;
  subtitle?: string;
  rows: readonly SettingRow[];
  footer?: ReactNode;
}
