import type { BadgeTone } from '@matrimony/ui';

export interface ConsentView {
  id: string;
  name: string;
  statusLabel: string;
  tone: BadgeTone;
  detail: string;
  canWithdraw: boolean;
}
