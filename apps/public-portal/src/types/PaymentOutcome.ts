import type { NoticeTone } from '@matrimony/ui';

export interface PaymentOutcome {
  tone: NoticeTone;
  title: string;
  message: string;
}
